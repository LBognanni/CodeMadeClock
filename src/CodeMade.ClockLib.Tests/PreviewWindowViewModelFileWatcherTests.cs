using System.IO;
using CodeMade.ClockLib.Reactive;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.ClockLib.Tests.TestResources;
using CodeMade.Graphics.Timed;
using NodaTime;
using NSubstitute;
using NUnit.Framework;
using SkiaSharp;

namespace CodeMade.ClockLib.Tests;

[TestFixture]
public class PreviewWindowViewModelFileWatcherTests
{
    private PreviewWindowViewModel? _viewModel;
    private TestTimeProvider? _timeProvider;
    private TestDialogService? _dialogService;
    private MockFileWatcher? _fileWatcher;
    private string? _testDirectory;
    private string? _testSkinFile;

    [SetUp]
    public void SetUp()
    {
        _timeProvider = new TestTimeProvider();
        _dialogService = new TestDialogService();
        _fileWatcher = new MockFileWatcher();
        
        // Create a temporary directory for testing
        _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDirectory);
        
        // Create a test skin file
        _testSkinFile = Path.Combine(_testDirectory, "test_skin.json");
        var testSkinContent = """
        {
            "Width": 100,
            "Height": 100,
            "Layers": [
                {
                    "Shapes": [
                        {
                            "$type": "CircleShape",
                            "Position": {
                                "X": 50,
                                "Y": 50
                            },
                            "Radius": 40,
                            "Color": "#ff0000"
                        }
                    ]
                }
            ]
        }
        """;
        File.WriteAllText(_testSkinFile, testSkinContent);
        
        _viewModel = new PreviewWindowViewModel(_timeProvider, _dialogService, _testSkinFile, _fileWatcher);
    }

    [TearDown]
    public void TearDown()
    {
        _viewModel?.Dispose();
        _timeProvider?.Dispose();
        _fileWatcher?.Dispose();
        
        // Clean up test directory
        if (_testDirectory != null && Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    [Test]
    public void Constructor_WithValidFile_ShouldInitializeCorrectly()
    {
        // Assert
        Assert.That(_viewModel, Is.Not.Null);
        Assert.That(_viewModel.AvailableSkins, Is.Not.Empty);
        Assert.That(_viewModel.SelectedSkin, Is.EqualTo("test_skin"));
    }

    [Test]
    public void LoadSelectedSkin_ShouldStartWatchingFile()
    {
        // Assert
        Assert.That(_fileWatcher!.IsWatching, Is.True);
        Assert.That(_fileWatcher.WatchedFilePath, Is.EqualTo(_testSkinFile));
    }

    [Test]
    public void Constructor_WithDirectory_LoadsSkinsFromThatDirectory()
    {
        var skinsDirectory = Path.Combine(_testDirectory!, "skins");
        var otherDirectory = Path.Combine(_testDirectory!, "other");
        Directory.CreateDirectory(skinsDirectory);
        Directory.CreateDirectory(otherDirectory);
        File.Copy(_testSkinFile!, Path.Combine(skinsDirectory, "inside.json"));
        File.Copy(_testSkinFile!, Path.Combine(otherDirectory, "outside.json"));

        using var viewModel = new PreviewWindowViewModel(_timeProvider!, _dialogService!, skinsDirectory, new MockFileWatcher());

        Assert.That(viewModel.AvailableSkins, Is.EqualTo(new[] { "inside" }));
        Assert.That(viewModel.SelectedSkin, Is.EqualTo("inside"));
        Assert.That(viewModel.PreviewImage, Is.Not.Null);
    }

    [Test]
    public void Constructor_WithFile_RendersThatSkin()
    {
        File.Copy(_testSkinFile!, Path.Combine(_testDirectory!, "a_first.json"));

        using var viewModel = new PreviewWindowViewModel(_timeProvider!, _dialogService!, _testSkinFile!, new MockFileWatcher());

        Assert.That(viewModel.SelectedSkin, Is.EqualTo("test_skin"));
        Assert.That(viewModel.PreviewImage, Is.Not.Null);
    }

    [Test]
    public void GetTime_ByDefault_ShowsTenTenTwentyFive()
    {
        Assert.That(_viewModel!.UseCurrentTime, Is.False);

        var shown = _viewModel.GetTime().InZone(DateTimeZoneProviders.Tzdb.GetSystemDefault()).TimeOfDay;

        Assert.That(shown, Is.EqualTo(new LocalTime(10, 10, 25)));
    }

    [Test]
    public void GetTime_WithUseCurrentTime_ReturnsTimeFromTimeProvider()
    {
        var now = Instant.FromUtc(2026, 12, 3, 17, 42, 7);
        _timeProvider!.SetTime(now);

        _viewModel!.UseCurrentTime = true;

        Assert.That(_viewModel.GetTime(), Is.EqualTo(now));
    }

    [TestCase(486.4, 600, 1.25, 100, 100, 608, TestName = "Width-limited, fractional area at 125%")]
    [TestCase(486.4, 300, 1.25, 100, 100, 375, TestName = "Height-limited square canvas at 125%")]
    [TestCase(500, 100, 1.5, 200, 100, 300, TestName = "Height-limited wide canvas at 150%")]
    [TestCase(355.42857142857144, 600, 1.75, 100, 100, 622, TestName = "Floating point area at 175%")]
    [TestCase(300, 300, 1.0, 100, 100, 300, TestName = "No scaling")]
    public void GetPreviewPixelWidth_FitsCanvasIntoAreaInDevicePixels(
        double areaWidth, double areaHeight, double scaling, int canvasWidth, int canvasHeight, int expected)
    {
        var width = PreviewWindowViewModel.GetPreviewPixelWidth(areaWidth, areaHeight, scaling, canvasWidth, canvasHeight);

        Assert.That(width, Is.EqualTo(expected));
    }

    [Test]
    public void RefreshPreview_RendersAtDevicePixelSizeAndDisplaysOneToOne()
    {
        _viewModel!.Scaling = 1.25f;
        _viewModel.UpdatePreviewSize(486.4, 600);

        _viewModel.RefreshPreview();

        var bitmap = _viewModel.PreviewImage!.Get();
        Assert.Multiple(() =>
        {
            Assert.That(bitmap.Width, Is.EqualTo(608));
            Assert.That(bitmap.Height, Is.EqualTo(608));
            Assert.That(_viewModel.PreviewDisplayWidth, Is.EqualTo(608 / 1.25).Within(1e-9));
            Assert.That(_viewModel.PreviewDisplayHeight, Is.EqualTo(608 / 1.25).Within(1e-9));
        });
    }

    [Test]
    public void RefreshPreview_RendersANewPreviewImage()
    {
        var before = _viewModel!.PreviewImage;

        _viewModel.RefreshPreview();

        Assert.That(_viewModel.PreviewImage, Is.Not.Null);
        Assert.That(_viewModel.PreviewImage, Is.Not.SameAs(before));
    }

    [Test]
    public void GetPreviewPng_ReturnsPngOfCurrentPreview()
    {
        var png = _viewModel!.GetPreviewPng();

        Assert.That(png, Is.Not.Null);
        using var decoded = SKBitmap.Decode(png);
        Assert.That(decoded, Is.Not.Null);
        Assert.That(decoded.Width, Is.EqualTo(_viewModel.PreviewImage!.Get().Width));
    }

    [Test]
    public void SavePreview_WritesPngNextToSkinFile()
    {
        var savedPath = _viewModel!.SavePreview();

        var expectedPath = Path.Combine(_testDirectory!, "test_skin.png");
        Assert.That(savedPath, Is.EqualTo(expectedPath));
        using var saved = SKBitmap.Decode(expectedPath);
        Assert.That(saved, Is.Not.Null);
        Assert.That(saved.Width, Is.EqualTo(_viewModel.PreviewImage!.Get().Width));
        Assert.That(saved.Height, Is.EqualTo(_viewModel.PreviewImage!.Get().Height));
    }

    [Test]
    public void Dispose_ShouldUnsubscribeFromFileWatcher()
    {
        // Act
        _viewModel?.Dispose();
        
        Assert.IsFalse(_fileWatcher?.IsWatching);
    }

}

/// <summary>
/// Test implementation of ITimeProvider for testing purposes.
/// </summary>
public class TestTimeProvider : ITimeProvider, IDisposable
{
    private Instant _currentTime = SystemClock.Instance.GetCurrentInstant();

    public Instant GetTime() => _currentTime;

    public void SetTime(Instant time) => _currentTime = time;

    public void Dispose()
    {
        // Nothing to dispose
    }
}

/// <summary>
/// Test implementation of IDialogService for testing purposes.
/// </summary>
public class TestDialogService : IDialogService
{
    /// <summary>
    /// The path the open file dialog returns; empty means the user cancelled.
    /// </summary>
    public string OpenFileResult { get; set; } = string.Empty;

    public Task<string> ShowOpenFileDialogAsync(string title, string filter)
    {
        return Task.FromResult(OpenFileResult);
    }

    public Task<bool> ShowConfirmationAsync(string message, string title)
    {
        return Task.FromResult(true);
    }

    public Task ShowErrorAsync(string message, string title)
    {
        return Task.CompletedTask;
    }
}
