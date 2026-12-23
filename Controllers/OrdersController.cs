using System.Security.Claims;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Tags("Orders")]
[Authorize]   // any valid token; roles arrive Day 62
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly Microsoft.AspNetCore.Authorization
        .IAuthorizationService _auth;
    private readonly PhotoService _photos;
    private readonly Storage.IFileStorage _storage;
    private readonly ComplaintService _complaints;
    private readonly Ai.ComplaintClassifier _classifier;
    private readonly Jobs.JobQueue _queue;

    public OrdersController(IOrderService orders,
        Microsoft.AspNetCore.Authorization.IAuthorizationService auth,
        PhotoService photos, Storage.IFileStorage storage,
        ComplaintService complaints,
        Ai.ComplaintClassifier classifier,
        Jobs.JobQueue queue)
    {
        _orders = orders;
        _auth = auth;
        _photos = photos;
        _storage = storage;
        _complaints = complaints;
        _classifier = classifier;
        _queue = queue;
    }

    /// <summary>Reads one order by id.</summary>
    /// <response code="200">The order.</response>
    /// <response code="404">No such order.</response>
    // GET /api/v1/orders/{id} -> 200, or 404 when it does not exist.
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOne(int id)
    {
        // Load, then authorize, then act. 404 first, then 403.
        var found = _orders.GetById(id);
        if (found is null) return OrderNotFound(id, HttpContext.TraceIdentifier);
        var result = await _auth.AuthorizeAsync(User, found,
            AddisEats.Api.Authorization.OrderOperations.Read);
        if (!result.Succeeded) return Forbid();   // 403, not 401
        return found.ToDto();
    }

    /// <summary>Places a new order for delivery.</summary>
    /// <response code="201">The order was placed; totals are
    /// computed by the server.</response>
    /// <response code="400">A field failed validation.</response>
    /// <response code="404">The restaurant or an item does not
    /// exist.</response>
    /// <response code="409">The restaurant is closed.</response>
    /// <response code="422">An item is not on this restaurant's
    /// menu.</response>
    // POST /api/v1/orders -> 201 with a Location header for the new order.
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [Authorize(Roles = "Customer")]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("orders")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        // The service decides; the controller only translates.
        var customerId = int.Parse(User.FindFirstValue(
            System.Security.Claims.ClaimTypes.NameIdentifier)!);
        var result = _orders.Place(req, customerId);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        var order = result.Value!;
        return CreatedAtAction(nameof(GetOne),
                               new { id = order.Id },
                               order.ToDto());
    }

    /// <summary>Changes an order's status, e.g. to Cancelled.</summary>
    /// <response code="200">The updated order.</response>
    /// <response code="404">No such order.</response>
    /// <response code="409">The order is already delivered or
    /// cancelled.</response>
    // PATCH /api/v1/orders/{id}/status -> 200 with the updated order, or 404.
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(
        int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var existing = _orders.GetById(id);
        if (existing is null)
            return OrderNotFound(id, HttpContext.TraceIdentifier);
        // Cancelling and updating are different operations with
        // different rules in the matrix.
        var operation = req.Status == OrderStatus.Cancelled
            ? AddisEats.Api.Authorization.OrderOperations.Cancel
            : AddisEats.Api.Authorization.OrderOperations.UpdateStatus;
        var allowed = await _auth.AuthorizeAsync(
            User, existing, operation);
        if (!allowed.Succeeded) return Forbid();   // 403, not 401
        var result = _orders.UpdateStatus(id, req.Status);
        if (!result.IsSuccess) return result.Error!.ToProblem(this);
        return result.Value!.ToDto();
    }

    private static ObjectResult OrderNotFound(int id, string traceId)
        => ProblemResults.Create(404, "ORDER_NOT_FOUND",
            "Order not found",
            $"We could not find order {id}.", traceId);

    /// <summary>Assigned courier uploads a delivery confirmation.</summary>
    [Authorize(Roles = "Courier")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [HttpPost("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadConfirmation(
        int id, IFormFile file, CancellationToken ct)
    {
        var order = _orders.GetById(id);
        if (order is null) return OrderNotFound(id, HttpContext.TraceIdentifier);
        var can = await _auth.AuthorizeAsync(User, order,
            AddisEats.Api.Authorization.OrderOperations.UpdateStatus);
        if (!can.Succeeded) return Forbid();
        var result = await _photos.SavePhotoAsync(file, ct);
        if (!result.IsSuccess)
        {
            var pd = new ProblemDetails
            {
                Status = result.Error!.Status,
                Title = result.Error.Message
            };
            pd.Extensions["code"] = result.Error.Code;
            pd.Extensions["traceId"] = HttpContext.TraceIdentifier;
            return StatusCode(result.Error.Status, pd);
        }
        var old = order.ConfirmationPhoto;
        order.ConfirmationPhoto = result.Value;
        order.ConfirmationOriginalName =
            Path.GetFileName(file.FileName);
        if (old is not null) await _storage.DeleteAsync(old, ct);
        return Created($"/api/v1/orders/{id}/confirmation-photo",
            new { photo = $"/api/v1/orders/{id}/confirmation-photo" });
    }

    /// <summary>Reads the confirmation. Private, never cached.</summary>
    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReadConfirmation(
        int id, CancellationToken ct)
    {
        var order = _orders.GetById(id);
        if (order?.ConfirmationPhoto is null)
            return OrderNotFound(id, HttpContext.TraceIdentifier);
        // The photograph inherits the order's rules.
        var can = await _auth.AuthorizeAsync(User, order,
            AddisEats.Api.Authorization.OrderOperations.Read);
        if (!can.Succeeded) return Forbid();
        var stream = await _storage.OpenAsync(
            order.ConfirmationPhoto, ct);
        if (stream is null)
            return OrderNotFound(id, HttpContext.TraceIdentifier);
        Response.Headers.CacheControl = "private, no-store";
        return File(stream,
            MenuItemPhotosController.ContentTypeFor(
                order.ConfirmationPhoto));
    }

    /// <summary>Raises a complaint. Stored first, classified later.</summary>
    [HttpPost("{id:int}/complaints")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RaiseComplaint(
        int id, [FromBody] CreateComplaintRequest req)
    {
        var order = _orders.GetById(id);
        if (order is null)
            return OrderNotFound(id, HttpContext.TraceIdentifier);
        var can = await _auth.AuthorizeAsync(User, order,
            AddisEats.Api.Authorization.OrderOperations.Read);
        if (!can.Succeeded) return Forbid();
        var complaint = _complaints.Add(id, req.Text);
        // 201 immediately: nothing waits for the model.
        _ = _queue.EnqueueAsync(new Jobs.Job(
            "ClassifyComplaint",
            (sp, ct) => _classifier.ClassifyAsync(complaint)));
        return Created($"/api/v1/orders/{id}/complaints/{complaint.Id}",
            new ComplaintDto(complaint.Id, id, complaint.Category));
    }
}
