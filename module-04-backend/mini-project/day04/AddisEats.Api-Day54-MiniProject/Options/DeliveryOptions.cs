namespace AddisEats.Api.Options;

// Matches the "Delivery" section in appsettings.json.
public class DeliveryOptions
{
    public decimal FreeAboveEtb { get; set; }
    public decimal DefaultFeeEtb { get; set; }
}
