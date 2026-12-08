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

// Exercise 4: record vs class equality
Console.WriteLine("\n=== Exercise 4: Record vs Class Equality ===");
var customerRecord1 = new Customer("Abebe", "+251911223344");
var customerRecord2 = new Customer("Abebe", "+251911223344");
Console.WriteLine($"Record equality (==): {customerRecord1 == customerRecord2}");

var customerClass1 = new CustomerClass("Abebe", "+251911223344");
var customerClass2 = new CustomerClass("Abebe", "+251911223344");
Console.WriteLine($"Class equality (==):  {customerClass1 == customerClass2}");
// Records compare by value (their properties), whereas classes compare by reference (memory address) by default.

// Exercise 5: LINQ Chains on List<Order>
Console.WriteLine("\n=== Exercise 5: LINQ Queries on List<Order> ===");
var baseTime = new DateTime(2026, 12, 8, 12, 0, 0);
List<Order> orders = Enumerable.Range(1, 25)
    .Select(i => new Order(
        Id: i,
        CustomerName: i switch
        {
            <= 5 => "Zewdu",
            <= 10 => "Abebe",
            <= 15 => "Sara",
            <= 20 => "Hanna",
            _ => "Dawit"
        },
        Area: (i % 3) switch
        {
            0 => "Bole",
            1 => "Kazanchis",
            _ => "Piassa"
        },
        TotalEtb: 300m + (i * 45m),
        CreatedAt: baseTime.AddMinutes(i * 10)))
    .ToList();

var boleOver500 = orders
    .Where(o => o.Area == "Bole" && o.TotalEtb > 500m)
    .ToList();
Console.WriteLine($"Bole orders > 500 ETB ({boleOver500.Count}): {string.Join(", ", boleOver500.Select(o => $"#{o.Id} ({o.TotalEtb:N2})"))}");

var sortedCustomers = orders
    .Select(o => o.CustomerName)
    .Distinct()
    .OrderBy(name => name)
    .ToList();
Console.WriteLine($"Sorted customers: {string.Join(", ", sortedCustomers)}");

decimal kazanchisRevenue = orders
    .Where(o => o.Area == "Kazanchis")
    .Sum(o => o.TotalEtb);
Console.WriteLine($"Kazanchis total revenue: {kazanchisRevenue:N2} ETB");

var page3NewestFirst = orders
    .OrderByDescending(o => o.CreatedAt)
    .Skip((3 - 1) * 10)
    .Take(10)
    .ToList();
Console.WriteLine($"Page 3 (10/page, newest first): {string.Join(", ", page3NewestFirst.Select(o => $"#{o.Id}"))}");

// Exercise 6: IDiscountPolicy interface and open/closed third policy
Console.WriteLine("\n=== Exercise 6: IDiscountPolicy ===");
decimal orderSubtotal = 1000m;
PrintDiscountedTotal("Ten Percent Off", orderSubtotal, new TenPercentDiscountPolicy());
PrintDiscountedTotal("50 ETB Off", orderSubtotal, new FiftyEtbOffDiscountPolicy());
PrintDiscountedTotal("VIP 15% Off (3rd policy)", orderSubtotal, new VipFifteenPercentDiscountPolicy());

// Exercise 7: ArgumentException + try / catch / finally
Console.WriteLine("\n=== Exercise 7: Exception Handling & finally ===");
RunAmountCheck(250m);
RunAmountCheck(-10m);

static void RunAmountCheck(decimal amount)
{
    try
    {
        AmountValidator.EnsurePositive(amount);
        Console.WriteLine($"Valid ETB amount: {amount:N2}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Caught ArgumentException: {ex.Message}");
    }
    finally
    {
        Console.WriteLine($"[finally] Cleanup completed for amount {amount:N2}");
    }
}

static void PrintDiscountedTotal(string label, decimal amount, IDiscountPolicy policy) =>
    Console.WriteLine($"{label,-26}: {amount:N2} -> {policy.Apply(amount):N2} ETB");

static class AmountValidator
{
    public static void EnsurePositive(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentException("Amount must be greater than 0 ETB.", nameof(amount));
        }
    }
}

interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

class TenPercentDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

class FiftyEtbOffDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}

class VipFifteenPercentDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.85m;
}

record Order(int Id, string CustomerName, string Area, decimal TotalEtb, DateTime CreatedAt);

record Customer(string Name, string PhoneNumber);

class CustomerClass(string Name, string PhoneNumber)
{
    public string Name { get; } = Name;
    public string PhoneNumber { get; } = PhoneNumber;
}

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
