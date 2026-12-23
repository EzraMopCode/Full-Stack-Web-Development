namespace AddisEats.Api.Services;

// The time is captured once, when this object is constructed.
// That makes the DI lifetime visible: a new object means a new time.
public class SystemClock : IClock
{
    private readonly DateTime _capturedAtConstruction = DateTime.UtcNow;

    public DateTime UtcNow => _capturedAtConstruction;
}
