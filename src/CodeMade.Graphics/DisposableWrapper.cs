namespace CodeMade.Graphics;

public static class DisposableExtensions
{
    public static DisposableWrapper<T> Wrap<T>(this T disposable) where T : class, IDisposable 
        => new DisposableWrapper<T>(disposable);
}

/// <summary>
/// Guard against unwanted dispose of underlying skia resources
/// </summary>
/// <typeparam name="T"></typeparam>
public class DisposableWrapper<T> : IDisposable where T : IDisposable
{
    private readonly T _disposable;
    private bool _disposed =  false;
    private object _locker = new object();

    public DisposableWrapper(T disposable)
    {
        _disposable = disposable;
    }
    
    public void Dispose()
    {
        lock (_locker)
        {
            if (!_disposed)
            {
                _disposed = true;
                _disposable.Dispose();
            }
            else
            {
                throw new ObjectDisposedException("Disposable Object was already disposed");
            }
        }
    }
    
    public bool IsDisposed => _disposed;

    public T Get()
    {
        lock (_locker)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException("Disposable Object was already disposed");
            }

            return _disposable;
        }
    }
}