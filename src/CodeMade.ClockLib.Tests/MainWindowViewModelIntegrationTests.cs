using Avalonia;
using Avalonia.Media;
using CodeMade.ClockLib.LocationMoving;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.ClockLib.Tests.TestResources;
using CodeMade.Graphics;
using NodaTime;
using NSubstitute;
using SkiaSharp;

namespace CodeMade.ClockLib.Tests;

/// <summary>
/// Integration tests for MainWindowViewModel focusing on property reactivity
/// </summary>
[TestFixture]
public class MainWindowViewModelIntegrationTests
{
    private SkinPackCollection _skinPackCollection;
    private string _tempDir;
    private string _fallBackDirectory;

    [SetUp]
    public void SetUp()
    {
        // Create a temporary directory with minimal skin pack structure
        _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDir);
        _fallBackDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_fallBackDirectory);
        SetupMinimalSkinPack();

        // Use the actual SkinPackCollection.Load method
        _skinPackCollection = SkinPackCollection.Load(_tempDir, _fallBackDirectory, Array.Empty<Type>());
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, true);
        }
    }

    private void SetupMinimalSkinPack()
    {
        // Create default pack directory
        var defaultDir = Path.Combine(_tempDir, "default");
        Directory.CreateDirectory(defaultDir);

        // Create minimal skinpack.json
        var skinPackJson = """
                           {
                               "Name": "Default",
                               "Description": "Default skin pack",
                               "Version": "1.0.0",
                               "Skins": [
                                   {
                                       "Name": "Default",
                                       "Description": "Default skin",
                                       "Definition": "default.json"
                                   }
                               ]
                           }
                           """;
        File.WriteAllText(Path.Combine(defaultDir, "skinpack.json"), skinPackJson);

        // Create minimal canvas definition
        var canvasJson = """
                         {
                             "Width": 256,
                             "Height": 256,
                             "Layers": []
                         }
                         """;
        File.WriteAllText(Path.Combine(defaultDir, "default.json"), canvasJson);
    }

    [Test]
    public void Width_WhenChanged_RaisesPropertyChangedEvent()
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Width))
                propertyChanged = true;
        };

        // Act
        viewModel.Width = 400;

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Width, Is.EqualTo(400));
    }

    [Test]
    public void Height_WhenChanged_RaisesPropertyChangedEvent()
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Height))
                propertyChanged = true;
        };

        // Act
        viewModel.Height = 300;

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Height, Is.EqualTo(300));
    }

    [Test]
    public void Location_WhenChanged_RaisesPropertyChangedEvent()
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.WindowPosition))
                propertyChanged = true;
        };

        // Act
        var newLocation = new PixelPoint(100, 150);
        viewModel.WindowPosition = newLocation;

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.WindowPosition, Is.EqualTo(newLocation));
    }

    [Test]
    public void Image_WhenChanged_RaisesPropertyChangedEvent() 
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Image))
                propertyChanged = true;
        };

        // Act
        using var bitmap = new SKBitmap(100, 100).Wrap();
        viewModel.Image = bitmap;

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Image, Is.EqualTo(bitmap));
    }

    [Test]
    public void SizeChanges_WhenThrottled_SavesSettingsOnce()
    {
        // Arrange
        var settings = new FakeSettings();
        // Use a more unique starting time for each test
        var (viewModel, timer) = BuildClockViewModel(settings);

        timer.AdvanceTime(500); // Wait for throttling to complete

        // Act - Make multiple rapid changes
        viewModel.Width = 250;
        viewModel.Height = 300;
        timer.AdvanceTime(2000); // Wait for throttling to complete
        timer.AdvanceTime(2000); // Wait for throttling to complete

        // Assert
        Assert.That(settings.SaveCount, Is.EqualTo(1));
        Assert.That(settings.Size.Width, Is.EqualTo(250));
    }


    [Test]
    public void LocationChanges_WhenThrottled_SavesSettingsOnce()
    {
        
        // Arrange
        var settings = new FakeSettings();
        var (viewModel, time)  = BuildClockViewModel(settings);
        time.AdvanceTime(500); // Wait for throttling to complete

        // Act - Make multiple rapid changes
        viewModel.WindowPosition = new PixelPoint(50, 60);
        viewModel.WindowPosition = new PixelPoint(100, 120);
        time.AdvanceTime(5000); // Wait for throttling to complete


        // Assert
        Assert.That(settings.SaveCount, Is.EqualTo(1));
        Assert.That(settings.Location, Is.EqualTo(new Point(100, 120)));
    }

    [Test]
    public void PropertiesInitialization_WithExistingSettings_LoadsCorrectValues()
    {
        // Arrange
        var settings = new FakeSettings();
        settings.HasSettings = true;
        settings.Size = new Size(320, 240);
        settings.Location = new Point(10, 20);
        var fixedLocation = new PixelPoint(15, 25);
        //_locationFixer.FixedLocation = fixedLocation;

        // Act
        var (viewModel, _) = BuildClockViewModel(settings);

        // Assert
        Assert.That(viewModel.Width, Is.EqualTo(320));
        Assert.That(viewModel.Height, Is.EqualTo(240));
        //Assert.That(viewModel.WindowPosition, Is.EqualTo(fixedLocation));
    }

    [Test]
    public void PropertiesInitialization_WithoutExistingSettings_UsesDefaultValues()
    {
        // Arrange
        var settings = new FakeSettings();
        settings.HasSettings = false;

        // Act
        var (viewModel, _)  = BuildClockViewModel();

        // Assert
        Assert.That(viewModel.Width, Is.EqualTo(256));
        Assert.That(viewModel.Height, Is.EqualTo(256));
        Assert.That(viewModel.WindowPosition, Is.EqualTo(new PixelPoint(0, 0)));
    }


    [TestCase(ZPositionType.AlwaysOnTop)]
    [TestCase(ZPositionType.Normal)]
    [TestCase(ZPositionType.AlwaysOnBottom)]
    public void Position_IsLoadedFromSettings(ZPositionType position)
    {
        var settings = new FakeSettings { ZPosition = position };

        var (viewModel, _) = BuildClockViewModel(settings);

        Assert.That(viewModel.Position, Is.EqualTo(position));
    }

    [TestCase(ZPositionType.AlwaysOnTop)]
    [TestCase(ZPositionType.Normal)]
    [TestCase(ZPositionType.AlwaysOnBottom)]
    public void SetPosition_SavesThePosition(ZPositionType position)
    {
        // Start from a different position, so that every case is a change
        var initial = position == ZPositionType.Normal ? ZPositionType.AlwaysOnTop : ZPositionType.Normal;
        var settings = new FakeSettings { ZPosition = initial };
        var (viewModel, time) = BuildClockViewModel(settings);
        time.AdvanceTime(500);
        settings.SaveCount = 0;

        viewModel.SetPosition(position);
        time.AdvanceTime(5000);

        Assert.That(viewModel.Position, Is.EqualTo(position));
        Assert.That(settings.ZPosition, Is.EqualTo(position));
        Assert.That(settings.SaveCount, Is.EqualTo(1));
    }

    [TestCase(ZPositionType.AlwaysOnTop, true, false, false)]
    [TestCase(ZPositionType.Normal, false, true, false)]
    [TestCase(ZPositionType.AlwaysOnBottom, false, false, true)]
    public void SetPosition_ChecksExactlyOnePosition(ZPositionType position, bool onTop, bool normal, bool onDesktop)
    {
        var (viewModel, _) = BuildClockViewModel();

        viewModel.SetPosition(position);

        Assert.Multiple(() =>
        {
            Assert.That(viewModel.IsAlwaysOnTop, Is.EqualTo(onTop));
            Assert.That(viewModel.IsNormal, Is.EqualTo(normal));
            Assert.That(viewModel.IsOnDesktop, Is.EqualTo(onDesktop));
        });
    }

    [Test]
    public void SetPosition_RaisesPropertyChangedForThePositionAndTheCheckMarks()
    {
        var (viewModel, _) = BuildClockViewModel();
        var changed = new List<string?>();
        viewModel.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

        viewModel.SetPosition(ZPositionType.AlwaysOnBottom);

        Assert.That(changed, Is.SupersetOf(new[]
        {
            nameof(viewModel.Position), nameof(viewModel.IsAlwaysOnTop),
            nameof(viewModel.IsNormal), nameof(viewModel.IsOnDesktop),
        }));
    }

    private (MainWindowViewModel, ManualTimeProvider) BuildClockViewModel(ISettings? settings = null,
        ILocationFixer? fixer = null)
    {
        var timeProvider = new ManualTimeProvider();
        return (new MainWindowViewModel(settings ?? new FakeSettings(), _skinPackCollection, new FakeTimer(),
            fixer ?? new FakeLocationFixer(), Substitute.For<IScreenProvider>(), scheduler: new TestThrottleService(new DefaultDispatcher(), timeProvider),
            throttleTimeInMs: 1, timeProvider: timeProvider), timeProvider);
    }

    #region Fake Implementations

    private class FakeSettings : ISettings
    {
        public bool HasSettings { get; set; } = true;
        public Point Location { get; set; } = new Point(0, 0);
        public string SelectedSkin { get; set; } = "Default";
        public string SelectedSkinpack { get; set; } = "Default";
        public Size Size { get; set; } = new Size(256, 256);

        public void Save()
        {
            Console.WriteLine($"Width: {Size.Width}, Height: {Size.Height}");
            SaveCount++;
        }

        public ZPositionType ZPosition { get; set; }

        public int SaveCount { get; set; }
    }

    private class FakeTimer : CodeMade.Graphics.Timed.ITimeProvider
    {
        public Instant GetTime() => SystemClock.Instance.GetCurrentInstant();
    }

    private class FakeLocationFixer : ILocationFixer
    {
        public Point FixedLocation { get; set; } = new Point(0, 0);

        public Point FixLocation(Point location, Size size)
        {
            return FixedLocation;
        }
    }

    #endregion
}