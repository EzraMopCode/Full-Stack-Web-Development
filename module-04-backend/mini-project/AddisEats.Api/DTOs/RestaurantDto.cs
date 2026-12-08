namespace AddisEats.Api.DTOs;

// Intentionally omits OwnerPhone and CommissionRate so internal business fields are never exposed.
public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    string Cuisine,
    decimal DeliveryFeeEtb);
