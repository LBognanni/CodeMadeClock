# CodeMade.Reactive

CodeMade.Reactive is a simplified, lightweight reactive programming library inspired by System.Reactive. It provides essential reactive patterns for building responsive applications with minimal overhead and complexity.

## Overview

The library focuses on three core concepts:
- **Property Change Observation**: React to property changes in ViewModels
- **Timed Operations**: Execute actions on intervals with proper cancellation
- **Thread Marshalling**: Safely execute code on different threads (UI, background)

## Core Classes

### ViewModel&lt;TThis&gt;

The base ViewModel class provides reactive property change notifications and timed operations. All ViewModels should inherit from this class.

```csharp
public class MyViewModel : ViewModel<MyViewModel>, IDisposable
{
    private string _name = "";
    private int _count = 0;

    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    public int Count
    {
        get => _count;
        set => this.RaiseAndSetIfChanged(ref _count, value);
    }

    public MyViewModel()
    {
        // React to property changes
        this.WhenAnyChanges(x => x.Name, () => 
        {
            Console.WriteLine($"Name changed to: {Name}");
        });

        // React to multiple property changes
        this.WhenAnyChanges(
            x => x.Name, 
            x => x.Count, 
            () => Console.WriteLine("Name or Count changed"));

        // Execute code every second
        this.Every(TimeSpan.FromSeconds(1), () => 
        {
            Count++;
        });
    }

    // Don't forget to call Dispose()!
    public void Dispose() => base.Dispose();
}
```

### Key Methods

#### RaiseAndSetIfChanged
Sets a backing field and raises PropertyChanged if the value actually changed.

```csharp
public string Title
{
    get => _title;
    set => this.RaiseAndSetIfChanged(ref _title, value);
}
```

#### WhenAnyChanges
Executes an action when one or more properties change. Supports 1-4 properties.

```csharp
// Single property
this.WhenAnyChanges(x => x.Name, OnNameChanged);

// Multiple properties
this.WhenAnyChanges(
    x => x.FirstName, 
    x => x.LastName, 
    UpdateFullName);
```

#### Every
Executes an action repeatedly at specified intervals. Automatically cancelled when ViewModel is disposed.

```csharp
// Update every 100ms
this.Every(TimeSpan.FromMilliseconds(100), UpdateClock);

// With custom dispatcher and time provider
this.Every(
    TimeSpan.FromSeconds(5), 
    SaveData, 
    new AvaloniaDispatcher(), 
    new SystemTimeProvider());
```


## Throttling

Throttling prevents excessive execution of expensive operations by ensuring they run at most once within a specified time window. This is particularly useful with `WhenAnyChanges` to avoid overwhelming the system when properties change rapidly.

```csharp
public class SettingsViewModel : ViewModel<SettingsViewModel>, IDisposable
{
    private string _searchText = "";
    
    public string SearchText
    {
        get => _searchText;
        set => this.RaiseAndSetIfChanged(ref _searchText, value);
    }

    public SettingsViewModel()
    {
        // Without throttling: searches on every keystroke
        // this.WhenAnyChanges(x => x.SearchText, PerformSearch);
        
        // With throttling: searches only after user stops typing for 300ms
        this.WhenAnyChanges(x => x.SearchText, 
          ((Action) PerformSearch).WithThrottling(TimeSpan.FromMilliseconds(300)));
        
        // For UI updates, use WithUIThrottling to marshal to UI thread
        this.WhenAnyChanges(x => x.SearchText, 
          ((Action) UpdateUI).WithUIThrottling(TimeSpan.FromMilliseconds(100));
    }

    private void PerformSearch() { /* Expensive search operation */ }
    private void UpdateUI() { /* Update UI elements */ }
}
```

## Dispatchers

Dispatchers control which thread actions execute on.

### IDispatcher Interface

```csharp
public interface IDispatcher
{
    Task InvokeAsync(Action action);
    Task InvokeAsync(Func<Task> asyncAction);
}
```

### Built-in Dispatchers

#### DefaultDispatcher
Executes actions synchronously on the current thread.

```csharp
var dispatcher = new DefaultDispatcher();
await dispatcher.InvokeAsync(() => Console.WriteLine("Hello"));
```

#### AvaloniaDispatcher
Marshals actions to the Avalonia UI thread.

```csharp
var dispatcher = new AvaloniaDispatcher();
// This will run on the UI thread
await dispatcher.InvokeAsync(() => myControl.Text = "Updated");
```

## Time Providers

Time providers abstract time operations for testing.

### IDelayProvider Interface

```csharp
public interface IDelayProvider
{
    Task Delay(TimeSpan delay, CancellationToken cancellationToken = default);
}
```

### SystemTimeProvider
Uses real system time for production code.

```csharp
var timeProvider = new SystemTimeProvider();
await timeProvider.Delay(TimeSpan.FromSeconds(1));
```

### Testing with Custom ThrottleService

For unit tests, you can pass a custom `IThrottleService` to control throttling behavior:

```csharp
// Disable throttling in tests for immediate execution
var immediateThrottleService = new ImmediateThrottleService();
var throttledAction = myAction.WithThrottling(TimeSpan.FromSeconds(1), immediateThrottleService);
```

## Testing

- You can implement your own `IDelayProvider` for unit tests to simulate time passage.
- You can also implement your own `IThrottleService` to control or disable throttling behavior in tests.
- Use the DefaultDispatcher to run tests synchronously.


## Best Practices

1. **Always implement IDisposable** and call `base.Dispose()` to clean up timers and cancellation tokens
1. **Use meaningful property names** in `WhenAnyChanges` expressions
1. **Throttle expensive operations** like file saves or network calls
1. **Use appropriate dispatchers** - AvaloniaDispatcher for UI updates, DefaultDispatcher for background work
1. **Test with custom time providers** to make tests deterministic and fast
1. **Keep actions lightweight** in `WhenAnyChanges` and `Every` callbacks
1. **Avoid circular dependencies** between property change handlers
1. **Avoid changing state inside property setters** they should only call the `RaiseAndSetIfChanged` method to notify changes. Any additional logic should be placed in the `WhenAnyChanges` handlers to maintain clear separation of concerns.

## Thread Safety

- ViewModels are **not thread-safe** by default
- Use appropriate dispatchers to marshal calls to the correct thread
- Property changes are automatically marshalled if using AvaloniaDispatcher
- Timer callbacks execute on background threads unless using a specific dispatcher
