namespace AddisEats.Api.Models;

// Price is decimal, never double: money must be exact.
public record MenuItem(int Id, string Name, string Category, decimal PriceEtb);
