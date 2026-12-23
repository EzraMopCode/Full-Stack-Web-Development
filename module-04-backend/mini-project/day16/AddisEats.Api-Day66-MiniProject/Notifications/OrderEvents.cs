using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

// Events state a fact; handlers decide who to tell. The order
// service never mentions email, SMS or channels.
public record OrderPlaced(Order Order);
public record OrderStatusChanged(Order Order);

public interface IOrderEventRaiser
{
    void Raise(OrderPlaced e);
    void Raise(OrderStatusChanged e);
}
