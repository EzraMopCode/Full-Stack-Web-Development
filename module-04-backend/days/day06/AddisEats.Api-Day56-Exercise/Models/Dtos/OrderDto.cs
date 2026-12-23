namespace AddisEats.Api.Models.Dtos;

// What HTTP sees for an order.
public record OrderDto(int Id, int RestaurantId, string Area, int Qty,
                       OrderStatus Status);
