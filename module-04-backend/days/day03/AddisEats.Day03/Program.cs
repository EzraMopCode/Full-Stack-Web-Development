// Exercise 1: DeliveryFee with switch expression and optional parameter
Console.WriteLine("=== Exercise 1: DeliveryFee ===");
Console.WriteLine($"Positional (Bole, true):   {DeliveryFee("Bole", true):N2} ETB");
Console.WriteLine($"Named (isVip: false):      {DeliveryFee(area: "Kazanchis", isVip: false):N2} ETB");
Console.WriteLine($"Default (Piassa):          {DeliveryFee("Piassa"):N2} ETB");

static decimal DeliveryFee(string area, bool isVip = false) =>
    isVip
        ? 0m
        : area.Trim().ToLowerInvariant() switch
        {
            "bole" => 60m,
            "kazanchis" => 75m,
            "piassa" => 90m,
            _ => 100m
        };

// Exercise 2: Method Overloading & Return-Type Overload Error
Console.WriteLine("\n=== Exercise 2: Describe Overloads ===");
Describer.Describe(14);
Describer.Describe("Doro Wat");
Describer.Describe(450.50m);

// Exercise 3: Restaurant with init-only Id, settable Name, and computed DisplayName
Console.WriteLine("\n=== Exercise 3: Restaurant ===");
var restaurant = new Restaurant { Id = 14, Name = "Yod Abyssinia", Area = "Bole" };
Console.WriteLine($"Initial: {restaurant.DisplayName} (Id={restaurant.Id})");
restaurant.Name = "Yod Abyssinia Traditional";
// restaurant.Id = 99; // Compile error CS8852: Init-only property 'Restaurant.Id' can only be assigned in an object initializer
Console.WriteLine($"Renamed: {restaurant.DisplayName} (Id={restaurant.Id})");

class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string DisplayName => $"{Name} ({Area})";
}

static class Describer
{
    public static void Describe(int restaurantId) =>
        Console.WriteLine($"Describe(int) chosen -> Restaurant #{restaurantId}");

    public static void Describe(string dishName) =>
        Console.WriteLine($"Describe(string) chosen -> Dish: {dishName}");

    public static void Describe(decimal priceEtb) =>
        Console.WriteLine($"Describe(decimal) chosen -> Price: {priceEtb:N2} ETB");

    // Adding a 4th overload differing only by return type causes compiler error CS0111:
    // error CS0111: Type 'Describer' already defines a member called 'Describe' with the same parameter types
    // public static string Describe(int restaurantId) => $"Restaurant #{restaurantId}";
}
