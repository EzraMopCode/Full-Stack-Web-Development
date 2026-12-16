using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order Place(CreateOrderRequest req);
    Order? GetById(int id);
    Order? UpdateStatus(int id, OrderStatus status);
}
