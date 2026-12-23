using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

// Twelve restaurants, uneven on purpose: Bole 5, Kazanchis 3,
// Piassa 2, Megenagna 2. More rows than one page of five,
// so paging and filtering can really be tested.
public static class RestaurantSeed
{
    public static IReadOnlyList<Restaurant> Restaurants { get; } = new List<Restaurant>
    {
        new() { Id = 1,  Name = "Yod Abyssinia",      Area = "Bole",      DeliveryFeeEtb = 80m,  OwnerPhone = "not-public", CommissionRate = 0.10m },
        new() { Id = 2,  Name = "Kategna",            Area = "Bole",      DeliveryFeeEtb = 70m,  OwnerPhone = "not-public", CommissionRate = 0.10m },
        new() { Id = 3,  Name = "Sishu Burger",       Area = "Bole",      DeliveryFeeEtb = 60m,  OwnerPhone = "not-public", CommissionRate = 0.12m },
        new() { Id = 4,  Name = "Mamma Mia",          Area = "Bole",      DeliveryFeeEtb = 90m,  OwnerPhone = "not-public", CommissionRate = 0.12m },
        new() { Id = 5,  Name = "Tomoca Coffee",      Area = "Bole",      DeliveryFeeEtb = 50m,  OwnerPhone = "not-public", CommissionRate = 0.08m },
        new() { Id = 6,  Name = "Habesha 2000",       Area = "Kazanchis", DeliveryFeeEtb = 75m,  OwnerPhone = "not-public", CommissionRate = 0.10m },
        new() { Id = 7,  Name = "Castelli",           Area = "Kazanchis", DeliveryFeeEtb = 100m, OwnerPhone = "not-public", CommissionRate = 0.15m },
        new() { Id = 8,  Name = "La Mandoline",       Area = "Kazanchis", DeliveryFeeEtb = 85m,  OwnerPhone = "not-public", CommissionRate = 0.12m },
        new() { Id = 9,  Name = "Taitu Hotel",        Area = "Piassa",    DeliveryFeeEtb = 65m,  OwnerPhone = "not-public", CommissionRate = 0.10m },
        new() { Id = 10, Name = "Anteneh Restaurant", Area = "Piassa",    DeliveryFeeEtb = 55m,  OwnerPhone = "not-public", CommissionRate = 0.08m },
        new() { Id = 11, Name = "Sholla Restaurant",  Area = "Megenagna", DeliveryFeeEtb = 70m,  OwnerPhone = "not-public", CommissionRate = 0.10m },
        new() { Id = 12, Name = "Zebra Grill",        Area = "Megenagna", DeliveryFeeEtb = 95m,  OwnerPhone = "not-public", CommissionRate = 0.12m }
    };
}
