using TravelHospitality.Api.Models;

namespace TravelHospitality.Api.Services;

public class ListingService
{
    private readonly Store _store;
    public ListingService(Store store) => _store = store;

    public ListingDto ToDto(Listing l)
    {
        var reviews = _store.Reviews
            .Where(r => r.ListingId == l.Id).ToList();
        return new ListingDto(l.Id, l.Title, l.City, l.Area,
            l.Description, l.PricePerNightEtb, l.MaxGuests,
            reviews.Count == 0 ? null
                : Math.Round(reviews.Average(r => r.Rating), 1),
            reviews.Count);
    }

    public IReadOnlyList<ListingDto> Search(string? city,
        decimal? maxPrice, int? guests, int page, int limit,
        decimal? minPrice = null, string? area = null, string? search = null,
        string? sort = null)
    {
        lock (_store.Gate)
        {
            var searchText = search;
            var q = _store.Listings.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(searchText))
                q = q.Where(l =>
                    l.Title.Contains(searchText,
                        StringComparison.OrdinalIgnoreCase) ||
                    l.Description.Contains(searchText,
                        StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(city))
                q = q.Where(l => l.City.Equals(city,
                    StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(area))
                q = q.Where(l => l.Area.Contains(area,
                    StringComparison.OrdinalIgnoreCase));
            if (minPrice is not null)
                q = q.Where(l => l.PricePerNightEtb >= minPrice);
            if (maxPrice is not null)
                q = q.Where(l => l.PricePerNightEtb <= maxPrice);
            if (guests is not null)
                q = q.Where(l => l.MaxGuests >= guests);
            var ordered = sort?.ToLowerInvariant() switch
            {
                "price-desc" => q.OrderByDescending(
                    l => l.PricePerNightEtb),
                "rating" => q.OrderByDescending(
                    l => ToDto(l).AverageRating ?? 0),
                _ => q.OrderBy(l => l.PricePerNightEtb),
            };
            return ordered
                .Skip((Math.Max(page, 1) - 1) *
                      Math.Clamp(limit, 1, 50))
                .Take(Math.Clamp(limit, 1, 50))
                .Select(ToDto).ToList();
        }
    }

    public Listing? GetById(int id)
    {
        lock (_store.Gate)
            return _store.Listings.FirstOrDefault(l => l.Id == id);
    }
}
