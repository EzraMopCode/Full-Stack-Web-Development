namespace AddisEats.Api.DTOs;

public record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int Limit,
    int TotalCount);
