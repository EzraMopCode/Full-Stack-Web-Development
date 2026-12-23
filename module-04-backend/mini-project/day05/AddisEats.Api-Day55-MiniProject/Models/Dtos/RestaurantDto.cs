namespace AddisEats.Api.Models.Dtos;

// The DTO: what HTTP sees. No OwnerPhone, no CommissionRate.
public record RestaurantDto(int Id, string Name, string Area,
                            decimal DeliveryFeeEtb);
