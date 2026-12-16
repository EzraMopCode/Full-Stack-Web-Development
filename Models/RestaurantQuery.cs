namespace AddisEats.Api.Models;

// The whole query string bound to one object.
// Defaults live here, not in every method signature.
// Filters are nullable: null means "not supplied".
public class RestaurantQuery
{
    public string? Area { get; set; }
    public List<string> Areas { get; set; } = new();
    public decimal? MaxFeeEtb { get; set; }
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
}
