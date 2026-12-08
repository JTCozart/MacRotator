using MacRotator.Core;

namespace MacRotator.Tests.Fakes;

public sealed class FakeWaiter : IWaiter
{
    public int WaitCount { get; private set; }

    public Task DelayAsync(TimeSpan duration, CancellationToken cancellationToken)
    {
        WaitCount++;
        return Task.CompletedTask;
    }
}
