namespace AddisEats.Api.Models;

// The whole query string bound to one object.
// Defaults live here, not in every method signature.
// Filters are nullable: null means "not supplied".
public class RestaurantQuery
{
    public string? Area { get; set; }
    public List<string> Areas { get; set; } = new();
    public decimal? MaxFeeEtb { get; set; }
    private int _page = 1;
    private int _limit = 20;

    // Page never goes below 1; limit is capped at 50 so no client
    // can ask for an unbounded collection.
    public int Page
    {
        get => _page;
        set => _page = Math.Max(1, value);
    }

    public int Limit
    {
        get => _limit;
        set => _limit = Math.Clamp(value, 1, 50);
    }
}
