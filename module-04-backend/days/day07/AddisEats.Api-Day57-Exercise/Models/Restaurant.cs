namespace AddisEats.Api.Models;

// The entity: what we store. OwnerPhone and CommissionRate are
// private business data and must never leave the API.
public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal DeliveryFeeEtb { get; set; }
    public bool IsActive { get; set; } = true;
    public string OwnerPhone { get; set; } = "";      // never public
    public decimal CommissionRate { get; set; }        // never public
}
