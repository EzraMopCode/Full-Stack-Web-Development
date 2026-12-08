# AddisEats.OrderBook

A .NET console application that manages a restaurant menu, places multi-line orders, and produces LINQ-powered sales reports.

## Structure (`namespace AddisEats.OrderBook`)
- `Models/MenuItem.cs` — `record MenuItem` (`Id`, `Name`, `Category`, `Price` in ETB; throws `ArgumentException` for non-positive price).
- `Models/OrderLine.cs` — `record OrderLine` (`Item`, `Quantity`, computed `LineTotal`; throws `ArgumentException` for non-positive quantity).
- `Models/Order.cs` — `class Order` (`Id`, `Customer`, `Area`, `Lines`, `CreatedAt`, computed `Total`).
- `Services/OrderBook.cs` — `class OrderBook` with LINQ-only queries:
  - `GetOrdersByArea(string area)` (sorted by `Total` descending)
  - `GetTotalRevenue()`
  - `GetBusiestCategory()` (safe on empty order book)
  - `GetPage(int pageNumber, int pageSize = 5)`

## Run
```bash
dotnet run --project module-04-backend/mini-project/AddisEats.OrderBook/AddisEats.OrderBook.csproj
```
