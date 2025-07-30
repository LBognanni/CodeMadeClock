using CodeMade.ClockLib.Reactive.Throttling;

namespace CodeMade.ClockLib.Tests;

public class ViewModelTests
{

    [Test]
    public void WhenSettingAPropertyTwice_ItRaisesTwoChangedEvents()
    {
        var sut = new TestViewModel();
        
        sut.Size = 1;
        sut.Size = 2;
        
        Assert.That(sut.SetCount, Is.EqualTo(2));
    }

    class TestViewModel : ViewModel<TestViewModel>
    {
        private int _size;
        public int SetCount = 0;

        public int Size
        {
            get => _size;
            set => this.RaiseAndSetIfChanged(ref this._size, value);
        }

        public TestViewModel()
        {
            _size = 0;
            this.WhenAnyChanges(x=>x.Size, (() => { SetCount++; }) );
        }
    }
}