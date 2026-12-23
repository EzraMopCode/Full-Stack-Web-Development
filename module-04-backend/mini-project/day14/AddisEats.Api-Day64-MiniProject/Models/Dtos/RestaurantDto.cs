namespace AddisEats.Api.Models.Dtos;

/// <summary>A restaurant as clients see it. No owner phone,
/// no commission rate.</summary>
/// <param name="Id">Restaurant id.</param>
/// <param name="Name">Display name, e.g. Yod Abyssinia.</param>
/// <param name="Area">Area of Addis Ababa, e.g. Bole.</param>
/// <param name="DeliveryFeeEtb">Delivery fee in ETB.</param>
public record RestaurantDto(int Id, string Name, string Area,
                            decimal DeliveryFeeEtb);
