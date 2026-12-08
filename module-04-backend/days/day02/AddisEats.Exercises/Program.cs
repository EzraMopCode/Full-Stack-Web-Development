// Exercise 2: Scaffold & Header
Console.WriteLine("Ezra Mesele");
Console.WriteLine(DateTime.Now.ToString("dd MMM yyyy"));
Console.WriteLine("CodeOps Module 4 — .NET track");

// Exercise 3: Primitive Types with Addis Eats Values
Console.WriteLine("\n--- Exercise 3: Primitive Types ---");
int restaurantId = 14;
long transactionReference = 9000123456789L;
decimal dishPriceEtb = 450.75m;
double deliveryDistanceKm = 4.6;
bool isRestaurantOpen = true;
char spiceLevel = 'H';
string deliveryZone = "Bole";

Console.WriteLine($"restaurantId ({restaurantId.GetType().Name}): {restaurantId}");
Console.WriteLine($"transactionReference ({transactionReference.GetType().Name}): {transactionReference}");
Console.WriteLine($"dishPriceEtb ({dishPriceEtb.GetType().Name}): {dishPriceEtb}");
Console.WriteLine($"deliveryDistanceKm ({deliveryDistanceKm.GetType().Name}): {deliveryDistanceKm}");
Console.WriteLine($"isRestaurantOpen ({isRestaurantOpen.GetType().Name}): {isRestaurantOpen}");
Console.WriteLine($"spiceLevel ({spiceLevel.GetType().Name}): {spiceLevel}");
Console.WriteLine($"deliveryZone ({deliveryZone.GetType().Name}): {deliveryZone}");

// Exercise 4: Right-Aligned Receipt Formatting
Console.WriteLine("\n--- Exercise 4: Receipt ---");
decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine($"{"Subtotal:",-14}{subtotal,10:N2}");
Console.WriteLine($"{"Delivery Fee:",-14}{deliveryFee,10:N2}");
Console.WriteLine($"{"Total (ETB):",-14}{total,10:N2}");

// Exercise 5: Integer Division Truncation vs Decimal
Console.WriteLine("\n--- Exercise 5: Division ---");
int intDivision = 7 / 2;
decimal decimalDivision = (decimal)7 / 2;

Console.WriteLine($"int division (7 / 2): {intDivision}");
Console.WriteLine($"decimal division ((decimal)7 / 2): {decimalDivision}");
// Use decimal for a delivery fee split three ways so fractional cents/birr are preserved accurately instead of being silently truncated.

// Exercise 6: Value vs Reference Semantics
Console.WriteLine("\n--- Exercise 6: Value vs Reference Semantics ---");

// int is a value type: assigning originalQty to copiedQty copies the actual value, so changing copiedQty does not affect originalQty.
int originalQty = 2;
int copiedQty = originalQty;
copiedQty = 5;
Console.WriteLine($"originalQty: {originalQty}, copiedQty: {copiedQty}");

// List<string> is a reference type: assigning originalCart to copiedCart copies the reference (pointer) to the same list in memory, so modifying copiedCart also mutates originalCart.
List<string> originalCart = ["Doro Wat", "Injera"];
List<string> copiedCart = originalCart;
copiedCart.Add("Shiro");
Console.WriteLine($"originalCart: [{string.Join(", ", originalCart)}]");
Console.WriteLine($"copiedCart:   [{string.Join(", ", copiedCart)}]");

// Exercise 7: Nullable String Length (3 Safe Ways)
Console.WriteLine("\n--- Exercise 7: Nullable Handling ---");
string? deliveryNote = null;

// 1. Explicit null check
if (deliveryNote is not null)
{
    Console.WriteLine($"Explicit check length: {deliveryNote.Length}");
}
else
{
    Console.WriteLine("Explicit check length: 0 (note is null)");
}

// 2. Null-coalescing operator (??)
int lengthWithCoalescing = (deliveryNote ?? string.Empty).Length;
Console.WriteLine($"Using ?? length: {lengthWithCoalescing}");

// 3. Null-conditional operator (?.)
int? lengthWithConditional = deliveryNote?.Length;
Console.WriteLine($"Using ?. length: {lengthWithConditional ?? 0}");

// Exercise 8: Safe ETB Amount Parsing with TryParse
Console.WriteLine("\n--- Exercise 8: ETB Amount Input ---");
Console.Write("Enter an ETB amount: ");
string? rawAmount = Console.ReadLine();

if (!decimal.TryParse(rawAmount, out decimal etbAmount) || etbAmount <= 0m)
{
    Console.WriteLine("Invalid input: please enter a positive numeric ETB amount.");
}
else
{
    Console.WriteLine($"Accepted ETB amount: {etbAmount:N2} ETB");
}
