using System.Collections.Concurrent;
using System.Diagnostics;

namespace Tiimely.Api.Features.Threads;

public interface IRunner
{
    Task<ThreadResult> RunAsync(RunSpec spec, IProgress<ThreadEvent> progress, CancellationToken ct);
}

public record WorkItem(string Id, int Seconds, string? BlocksOn);
public record RunSpec(IReadOnlyList<WorkItem> Items);
public record ThreadResult(double TotalSeconds);

public class Runner : IRunner
{
    public async Task<ThreadResult> RunAsync(RunSpec spec, IProgress<ThreadEvent> progress, CancellationToken ct)
    {
        Stopwatch stopWatch = Stopwatch.StartNew();

        var completedTasks = new ConcurrentDictionary<string, Task>();
        var sources = new ConcurrentDictionary<string, TaskCompletionSource>(StringComparer.OrdinalIgnoreCase);

        Task DoneOf(string id) =>
            completedTasks.GetOrAdd(id, _ => sources.GetOrAdd(id, _ => new(TaskCreationOptions.RunContinuationsAsynchronously)).Task);

        async Task RunOne(WorkItem w)
        {
            if (!string.IsNullOrWhiteSpace(w.BlocksOn))
                await DoneOf(w.BlocksOn!); // wait for the blocker to finish

            progress.Report(new(DateTimeOffset.UtcNow, w.Id, "Starting"));
            await Task.Delay(TimeSpan.FromSeconds(w.Seconds), ct);
            progress.Report(new(DateTimeOffset.UtcNow, w.Id, "Completed"));

            sources.GetOrAdd(w.Id, _ => new(TaskCreationOptions.RunContinuationsAsynchronously)).TrySetResult();
        }

        var tasks = spec.Items.Select(w => Task.Run(() => RunOne(w), ct)).ToArray();
        await Task.WhenAll(tasks);

        stopWatch.Stop();
        return new(stopWatch.Elapsed.TotalSeconds);
    }
}
