using System.Reactive.Concurrency;
using CodeMade.ClockLib.LocationMoving;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.ClockLib.Tests.TestResources;
using Microsoft.Reactive.Testing;
using NodaTime;
using ReactiveUI;
using ReactiveUI.Testing;
using SkiaSharp;

namespace CodeMade.ClockLib.Tests;

/// <summary>
/// Integration tests for frmClockViewModel focusing on property reactivity
/// </summary>
[TestFixture]
public class frmClockViewModelIntegrationTests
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
            if (args.PropertyName == nameof(viewModel.Size))
                propertyChanged = true;
        };

        // Act
        viewModel.Size = viewModel.Size with { Width = 400 };

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Size.Width, Is.EqualTo(400));
    }

    [Test]
    public void Height_WhenChanged_RaisesPropertyChangedEvent()
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Size))
                propertyChanged = true;
        };

        // Act
        viewModel.Size = viewModel.Size with { Height = 300 };

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Size.Height, Is.EqualTo(300));
    }

    [Test]
    public void Location_WhenChanged_RaisesPropertyChangedEvent()
    {
        // Arrange
        var (viewModel, _) = BuildClockViewModel();
        var propertyChanged = false;
        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Location))
                propertyChanged = true;
        };

        // Act
        var newLocation = new Point(100, 150);
        viewModel.Location = newLocation;

        // Assert
        Assert.That(propertyChanged, Is.True);
        Assert.That(viewModel.Location, Is.EqualTo(newLocation));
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
        using var bitmap = new SKBitmap(100, 100);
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
        viewModel.Size = new Size(200, 300);
        viewModel.Size = new Size(250, 300);
        timer.AdvanceTime(2000); // Wait for throttling to complete
        timer.AdvanceTime(2000); // Wait for throttling to complete

        // Assert
        Assert.That(settings.SaveCount, Is.EqualTo(1));
        Assert.That(settings.Size.Height, Is.EqualTo(300));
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
        viewModel.Location = new Point(50, 60);
        viewModel.Location = new Point(100, 120);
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
        var fixedLocation = new Point(15, 25);
        //_locationFixer.FixedLocation = fixedLocation;

        // Act
        var (viewModel, _) = BuildClockViewModel(settings);

        // Assert
        Assert.That(viewModel.Size.Width, Is.EqualTo(320));
        Assert.That(viewModel.Size.Height, Is.EqualTo(240));
        //Assert.That(viewModel.Location, Is.EqualTo(fixedLocation));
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
        Assert.That(viewModel.Size.Width, Is.EqualTo(256));
        Assert.That(viewModel.Size.Height, Is.EqualTo(256));
        Assert.That(viewModel.Location, Is.EqualTo(new Point(0, 0)));
    }


    private (frmClockViewModel, ManualTimeProvider) BuildClockViewModel(ISettings? settings = null,
        ILocationFixer? fixer = null)
    {
        var timeProvider = new ManualTimeProvider();
        return (new frmClockViewModel(settings ?? new FakeSettings(), _skinPackCollection, new FakeTimer(),
            fixer ?? new FakeLocationFixer(), scheduler: new TestThrottleService(new DefaultDispatcher(), timeProvider),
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

        public int SaveCount { get; set; }
    }

    private class FakeTimer : CodeMade.Graphics.Timed.ITimer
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