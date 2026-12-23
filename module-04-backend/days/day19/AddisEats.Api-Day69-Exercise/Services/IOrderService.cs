using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    // Can fail as a business rule, so it returns a Result.
    Result<Order> Place(CreateOrderRequest req, int customerId);
    Order? GetById(int id);
    Result<Order> UpdateStatus(int id, OrderStatus status);
    IEnumerable<string> ConfirmationNames();
}
