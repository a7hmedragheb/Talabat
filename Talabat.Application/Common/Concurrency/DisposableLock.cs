namespace Talabat.Application.Common.Concurrency;

public class DisposableLock : IDisposable
{
    private readonly Action _releaseAction;
    private bool _disposed = false;

    public DisposableLock(Action releaseAction)
    {
        _releaseAction = releaseAction;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _releaseAction();
            _disposed = true;
        }
    }
}