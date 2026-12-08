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
