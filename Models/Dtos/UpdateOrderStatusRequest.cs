namespace AddisEats.Api.Models.Dtos;

/// <summary>The new status only, e.g. Cancelled.</summary>
/// <param name="Status">Placed, Preparing, OnTheWay, Delivered
/// or Cancelled.</param>
public record UpdateOrderStatusRequest(OrderStatus Status);
