using System.Threading.Channels;

namespace AddisEats.Api.Jobs;

// One job = work to run off the request path. It never carries
// the request CancellationToken: that token dies with the
// response, and the job would cancel itself.
public record Job(string Kind,
    Func<IServiceProvider, CancellationToken, Task> Run);

public class JobQueue
{
    private readonly Channel<Job> _channel =
        Channel.CreateBounded<Job>(
            new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait
            });

    public ValueTask EnqueueAsync(Job job) =>
        _channel.Writer.WriteAsync(job);

    public IAsyncEnumerable<Job> ReadAllAsync(
        CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}
