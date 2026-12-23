using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

public static class OrderMapping
{
    public static OrderDto ToDto(this Order o)
        => new OrderDto(o.Id, o.RestaurantId, o.Area, o.Phone, o.Items,
                        o.SubtotalEtb, o.DeliveryFeeEtb, o.TotalEtb,
                        o.Status);
}
