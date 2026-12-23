namespace AddisEats.Api.Models.Dtos;

// Every collection answers in this one envelope shape.
// A single item is not wrapped.
public record PagedResult<T>(IReadOnlyList<T> Data, int Page,
                             int PageSize, int Total);
