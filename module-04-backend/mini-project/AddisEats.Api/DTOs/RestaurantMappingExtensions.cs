using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

public static class RestaurantMappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant restaurant) =>
        new(
            restaurant.Id,
            restaurant.Name,
            restaurant.Area,
            restaurant.Cuisine,
            restaurant.DeliveryFeeEtb);
}
