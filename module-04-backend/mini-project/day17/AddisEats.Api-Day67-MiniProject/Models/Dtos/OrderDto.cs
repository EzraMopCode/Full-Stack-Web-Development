namespace AddisEats.Api.Models.Dtos;

// What HTTP sees for an order, including the server-computed totals.
public record OrderDto(int Id, int RestaurantId, string Area,
                       string Phone, IReadOnlyList<OrderLine> Items,
                       decimal SubtotalEtb, decimal DeliveryFeeEtb,
                       decimal TotalEtb, OrderStatus Status);
