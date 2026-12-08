namespace AddisEats.Api.Services;

public class CapturedClock : IClock
{
    public DateTime UtcNow { get; } = DateTime.UtcNow;
}
