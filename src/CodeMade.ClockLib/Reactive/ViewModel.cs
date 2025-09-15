using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace CodeMade.ClockLib.Reactive;

public class ViewModel<TThis> : INotifyPropertyChanged where TThis : ViewModel<TThis>, IDisposable
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private List<(string[] PropertyNames, Action action)> _listeners = new();

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        foreach (var (properties, action) in _listeners)
        {
            if (properties.Contains(propertyName))
            {
                action();
            }
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool RaiseAndSetIfChanged<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void WhenAnyChanges<TRet>(Expression<Func<TThis, TRet>> property1, Action action)
    {
        var propertyName = FindPropertyName(property1);
        WhenAnyChanges(action, propertyName);
    }

    protected void WhenAnyChanges<TRet1, TRet2>(
        Expression<Func<TThis, TRet1>> property1,
        Expression<Func<TThis, TRet2>> property2, Action action)
    {
        WhenAnyChanges(action, FindPropertyNames(property1, property2));
    }

    protected void WhenAnyChanges<TRet1, TRet2, TRet3>(
        Expression<Func<TThis, TRet1>> property1,
        Expression<Func<TThis, TRet2>> property2, 
        Expression<Func<TThis, TRet3>> property3, 
        Action action)
    {
        WhenAnyChanges(action, FindPropertyNames(property1, property2, property3));
    }

    protected void WhenAnyChanges<TRet1, TRet2, TRet3, TRet4>(
        Expression<Func<TThis, TRet1>> property1,
        Expression<Func<TThis, TRet2>> property2, 
        Expression<Func<TThis, TRet3>> property3,
        Expression<Func<TThis, TRet4>> property4, 
        Action action)
    {
        WhenAnyChanges(action, FindPropertyNames(property1, property2, property3, property4));
    }

    protected void WhenAnyChanges<TRet1, TRet2, TRet3, TRet4, TRet5>(
        Expression<Func<TThis, TRet1>> property1,
        Expression<Func<TThis, TRet2>> property2, 
        Expression<Func<TThis, TRet3>> property3,
        Expression<Func<TThis, TRet4>> property4,
        Expression<Func<TThis, TRet5>> property5, 
        Action action)
    {
        WhenAnyChanges(action, FindPropertyNames(property1, property2, property3, property4, property5));
    }

    protected void WhenAnyChanges<TRet1, TRet2, TRet3, TRet4, TRet5, TRet6>(
        Expression<Func<TThis, TRet1>> property1,
        Expression<Func<TThis, TRet2>> property2, 
        Expression<Func<TThis, TRet3>> property3,
        Expression<Func<TThis, TRet4>> property4,
        Expression<Func<TThis, TRet5>> property5, 
        Expression<Func<TThis, TRet6>> property6, 
        Action action)
    {
        WhenAnyChanges(action, FindPropertyNames(property1, property2, property3, property4, property5, property6));
    }

    private void WhenAnyChanges(Action action, params string[] propertyNames)
    {
        _listeners.Add((propertyNames, action));
    }

    private string FindPropertyName(LambdaExpression expression)
    {
        var expressionBody = expression.Body;
    
        if (expressionBody is UnaryExpression { Operand: MemberExpression memberOperand })
        {
            return memberOperand.Member.Name;
        }
        
        if (expressionBody.NodeType != ExpressionType.MemberAccess)
        {
            throw new ArgumentException("The expression does not have valid member access", nameof(expression));
        }

        return ((MemberExpression)expressionBody).Member.Name;
    }

    private string[] FindPropertyNames(params LambdaExpression[] expressions) =>
        expressions.Select(FindPropertyName).ToArray();

    private readonly List<Timer> _timers = new();
    public void Every(TimeSpan interval, Action action, IDispatcher? dispatcher = null, IDelayProvider? timeProvider = null)
    {
        timeProvider ??= new SystemTimeProvider();
        dispatcher ??= new DefaultDispatcher();
        var cts = new CancellationTokenSource();
        _cancellationTokenSources.Add(cts);
        _timers.Add(new Timer(cts.Token, interval, action, dispatcher, timeProvider));
    }
    
    private List<CancellationTokenSource> _cancellationTokenSources = new();
    
    public void Dispose()
    {
        _timers.ForEach(t => t.Dispose());
        _cancellationTokenSources.ForEach(t => t.Dispose());
    }

    class Timer : IDisposable
    {
        private readonly CancellationToken _cancellationToken;
        private bool _disposed = false;

        public Timer(CancellationToken cancellationToken, TimeSpan time, Action action, IDispatcher dispatcher, IDelayProvider timeProvider)
        {
            _cancellationToken = cancellationToken;
            
            Task.Run(async () =>
            {
                while (!_cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        await timeProvider.Delay(time,  _cancellationToken);
                        if (!_cancellationToken.IsCancellationRequested)
                        {
                            await dispatcher.InvokeAsync(action);
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }, _cancellationToken);
        }
        
        public void Dispose()
        {
            if(!_disposed)
            {
                _cancellationToken.ThrowIfCancellationRequested();
                _disposed = true;
            }
        }
    }
    
}