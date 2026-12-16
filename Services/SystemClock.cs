namespace AddisEats.Api.Services;

// The real clock. It reads the system time on every call.
public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
