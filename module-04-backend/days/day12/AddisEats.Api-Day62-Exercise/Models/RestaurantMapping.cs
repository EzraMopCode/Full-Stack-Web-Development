using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Models;

// One place decides which entity fields become public.
public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new RestaurantDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);
}
