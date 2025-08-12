using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.Tests.TestResources;
using NSubstitute;

namespace CodeMade.ClockLib.Tests;

public class ViewModelTests
{

    [Test]
    public void WhenSettingAPropertyTwice_ItRaisesTwoChangedEvents()
    {
        var sut = new TestViewModel(null);
        
        sut.Size = 1;
        sut.Size = 2;
        
        Assert.That(sut.SetCount, Is.EqualTo(2));
    }

    [Test]
    public async Task WhenSettingAPropertyOnATimer_ItRaisesTwoChangedEvents()
    {
        using var timer = new ManualTimeProvider();
        var sut = new TestViewModel(timer);
        await Task.Delay(60); // Gives .net the chance to start the Task.Run in background
        
        timer.AdvanceTime(100);
        Assert.That(sut.Timer, Is.EqualTo(1));
        timer.AdvanceTime(100);
        Assert.That(sut.Timer, Is.EqualTo(2));
    }

    class TestViewModel : ViewModel<TestViewModel>, IDisposable
    {
        private int _size;
        public int SetCount = 0;
        public int Timer = 0;

        public int Size
        {
            get => _size;
            set => this.RaiseAndSetIfChanged(ref this._size, value);
        }

        public TestViewModel(IDelayProvider? timeProvider)
        {
            _size = 0;
            this.WhenAnyChanges(x=>x.Size, (() => { SetCount++; }) );
            
            if(timeProvider != null)
            {
                this.Every(TimeSpan.FromMilliseconds(100), () => { Timer++; }, new DefaultDispatcher(), timeProvider);
            }
        }
    }
}