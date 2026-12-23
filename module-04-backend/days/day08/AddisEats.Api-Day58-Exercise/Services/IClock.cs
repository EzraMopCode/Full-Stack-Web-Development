namespace AddisEats.Api.Services;

// One small job: tell the current UTC time.
public interface IClock
{
    DateTime UtcNow { get; }
}
