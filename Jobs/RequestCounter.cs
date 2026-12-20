namespace AddisEats.Api.Jobs;

// Singleton mutable state needs Interlocked: plain _count++
// loses increments under concurrency (read-modify-write).
public class RequestCounter
{
    private long _count;
    public long Increment() => Interlocked.Increment(ref _count);
    public long Value => Interlocked.Read(ref _count);
}
