using MacRotator.Core;

namespace MacRotator.Infrastructure;

public sealed class TaskWaiter : IWaiter
{
    public Task DelayAsync(TimeSpan duration, CancellationToken cancellationToken) => Task.Delay(duration, cancellationToken);
}
