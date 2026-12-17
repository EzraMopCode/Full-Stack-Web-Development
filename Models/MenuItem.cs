namespace AddisEats.Api.Models;

// Price is decimal, never double: money must be exact.
public record MenuItem(int Id, int RestaurantId, string Name, string Category, decimal PriceEtb)
{
    public string? PhotoStoredName { get; set; }
    public string? PhotoOriginalName { get; set; }   // display only
}
