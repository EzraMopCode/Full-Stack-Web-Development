using AddisEats.OrderBook;

Console.WriteLine("=== Addis Eats — Order Book ===");

var orderBook = new OrderBook();
Console.WriteLine($"Empty book busiest category: {orderBook.GetBusiestCategory() ?? "None (empty)"}");

// Build menu
var menu = new List<MenuItem>
{
    new(1, "Doro Wat", "Traditional", 480m),
    new(2, "Kitfo", "Traditional", 550m),
    new(3, "Shiro Tegamino", "Vegan", 260m),
    new(4, "Special Tibs", "Grill", 520m),
    new(5, "Macchiato", "Beverage", 65m)
};

// Place 7 orders so pagination (5 per page) spans two distinct pages
orderBook.AddOrder(new Order(1, "Abebe", "Bole", [new OrderLine(menu[0], 2), new OrderLine(menu[4], 2)]));
orderBook.AddOrder(new Order(2, "Sara", "Kazanchis", [new OrderLine(menu[2], 3)]));
orderBook.AddOrder(new Order(3, "Dawit", "Bole", [new OrderLine(menu[1], 1), new OrderLine(menu[3], 1)]));
orderBook.AddOrder(new Order(4, "Hanna", "Piassa", [new OrderLine(menu[0], 1)]));
orderBook.AddOrder(new Order(5, "Kebede", "Bole", [new OrderLine(menu[3], 2), new OrderLine(menu[4], 3)]));
orderBook.AddOrder(new Order(6, "Mekdes", "Kazanchis", [new OrderLine(menu[2], 2), new OrderLine(menu[4], 1)]));
orderBook.AddOrder(new Order(7, "Yonas", "Bole", [new OrderLine(menu[0], 1), new OrderLine(menu[2], 1)]));

Console.WriteLine("\n--- Bole Orders (Total Descending) ---");
foreach (Order order in orderBook.GetOrdersByArea("Bole"))
{
    Console.WriteLine($"Order #{order.Id} | {order.Customer,-10} | {order.Total,10:N2} ETB");
}

Console.WriteLine($"\nTotal Revenue: {orderBook.GetTotalRevenue():N2} ETB");
Console.WriteLine($"Busiest Category: {orderBook.GetBusiestCategory() ?? "None"}");

Console.WriteLine("\n--- Page 1 (5 per page) ---");
foreach (Order order in orderBook.GetPage(1, 5))
{
    Console.WriteLine($"Order #{order.Id} | {order.Customer,-10} | {order.Area,-10} | {order.Total,10:N2} ETB");
}

Console.WriteLine("\n--- Page 2 (5 per page) ---");
foreach (Order order in orderBook.GetPage(2, 5))
{
    Console.WriteLine($"Order #{order.Id} | {order.Customer,-10} | {order.Area,-10} | {order.Total,10:N2} ETB");
}

Console.WriteLine("\n--- Validation Checks ---");
try
{
    _ = new MenuItem(99, "Invalid Dish", "Traditional", 0m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Price guard caught: {ex.Message}");
}

try
{
    _ = new OrderLine(menu[0], -2);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Quantity guard caught: {ex.Message}");
}
