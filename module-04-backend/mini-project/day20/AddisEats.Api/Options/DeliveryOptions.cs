using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Options;

public class DeliveryOptions
{
    [Range(0, 100000)] public decimal FreeAboveEtb { get; set; }
    [Range(0, 10000)] public decimal DefaultFeeEtb { get; set; }
}
