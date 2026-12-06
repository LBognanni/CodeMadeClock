using System.Text.Json;
using CodeMade.ClockLib.AutoStart;
using CodeMade.ClockLib.Reactive.Throttling;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.ClockLib.Tests.SkinPacks;
using CodeMade.ClockLib.Tests.TestResources;
using NSubstitute;

namespace CodeMade.ClockLib.Tests;

[TestFixture]
public class SettingsViewModelTests
{
    private const string SkinJson = @"{
    ""Width"": 101,
    ""Height"": 101,
    ""Layers"": [
        {
            ""Shapes"": [
                {
                    ""$type"": ""CircleShape"",
                    ""Position"": { ""X"": 49, ""Y"": 49 },
                    ""Radius"": 46,
                    ""Color"": ""#f268""
                }
            ]
        }
    ]
}";

    [TearDown]
    public void TearDown()
    {
        ThrottleServiceProvider.Reset();
    }

    [Test]
    public void UpdateRenderScaling_AlsoRerendersPreviewsOfPacksNotCurrentlyShown()
    {
        var throttle = new TestThrottleService();
        ThrottleServiceProvider.SetInstance(throttle); // disposed by Reset() in TearDown
        var packA = new SkinPack("PackA", "", Version.Parse("1.0.0"), new Skin("skin.json", "SkinA", ""));
        var packB = new SkinPack("PackB", "", Version.Parse("1.0.0"), new Skin("skin.json", "SkinB", ""));
        var reader = new FakeFileReader(new Dictionary<string, string>
        {
            ["skinpacks.json"] = "[\"pack_a\", \"pack_b\"]",
            ["pack_a/skinpack.json"] = JsonSerializer.Serialize(packA, SkinPackJsonContext.Default.SkinPack),
            ["pack_a/skin.json"] = SkinJson,
            ["pack_b/skinpack.json"] = JsonSerializer.Serialize(packB, SkinPackJsonContext.Default.SkinPack),
            ["pack_b/skin.json"] = SkinJson,
        });
        var skinPacks = new SkinPackCollection(reader, Substitute.For<IFileWriter>(), [typeof(object)]);
        var settings = Substitute.For<ISettings>();
        settings.SelectedSkinpack.Returns("PackA");
        settings.SelectedSkin.Returns("SkinA");

        using var viewModel = new SettingsViewModel(settings, skinPacks, new TestDialogService());
        viewModel.UpdateRenderScaling(2f);

        viewModel.SelectedSkinPack = "PackB";
        throttle.AdvanceTime(TimeSpan.FromSeconds(1));

        Assert.That(viewModel.Skins.Select(s => s.Skin.Name), Is.EqualTo(new[] { "SkinB" }));
        Assert.That(viewModel.Skins[0].PreviewImage?.Get().Width, Is.EqualTo(384));
    }

    private static SettingsViewModel CreateViewModel(IAutoStartService autoStart)
    {
        var pack = new SkinPack("PackA", "", Version.Parse("1.0.0"), new Skin("skin.json", "SkinA", ""));
        var reader = new FakeFileReader(new Dictionary<string, string>
        {
            ["skinpacks.json"] = "[\"pack_a\"]",
            ["pack_a/skinpack.json"] = JsonSerializer.Serialize(pack, SkinPackJsonContext.Default.SkinPack),
            ["pack_a/skin.json"] = SkinJson,
        });
        var skinPacks = new SkinPackCollection(reader, Substitute.For<IFileWriter>(), [typeof(object)]);
        var settings = Substitute.For<ISettings>();
        settings.SelectedSkinpack.Returns("PackA");
        settings.SelectedSkin.Returns("SkinA");
        return new SettingsViewModel(settings, skinPacks, new TestDialogService(), autoStart: autoStart);
    }

    private static IAutoStartService AutoStart(bool supported, bool enabled)
    {
        var autoStart = Substitute.For<IAutoStartService>();
        autoStart.IsSupported.Returns(supported);
        autoStart.IsEnabled.Returns(enabled);
        return autoStart;
    }

    [TestCase(true)]
    [TestCase(false)]
    public void StartAtLogin_StartsFromCurrentSystemState(bool enabled)
    {
        using var viewModel = CreateViewModel(AutoStart(supported: true, enabled));

        Assert.That(viewModel.IsStartAtLoginSupported, Is.True);
        Assert.That(viewModel.StartAtLogin, Is.EqualTo(enabled));
    }

    [Test]
    public void StartAtLogin_WhenUnavailable_ExplainsWhy()
    {
        using var viewModel = CreateViewModel(new NullAutoStartService("Only available in the AppImage"));

        Assert.That(viewModel.IsStartAtLoginSupported, Is.False);
        Assert.That(viewModel.StartAtLogin, Is.False);
        Assert.That(viewModel.StartAtLoginUnavailableReason, Is.EqualTo("Only available in the AppImage"));
    }

    [Test]
    public void SaveChanges_WhenStartAtLoginTicked_EnablesAutoStart()
    {
        var autoStart = AutoStart(supported: true, enabled: false);
        using var viewModel = CreateViewModel(autoStart);

        viewModel.StartAtLogin = true;
        viewModel.SaveChanges();

        autoStart.Received(1).Enable();
        autoStart.DidNotReceive().Disable();
    }

    [Test]
    public void SaveChanges_WhenStartAtLoginUnticked_DisablesAutoStart()
    {
        var autoStart = AutoStart(supported: true, enabled: true);
        using var viewModel = CreateViewModel(autoStart);

        viewModel.StartAtLogin = false;
        viewModel.SaveChanges();

        autoStart.Received(1).Disable();
        autoStart.DidNotReceive().Enable();
    }

    [Test]
    public void SaveChanges_WhenStartAtLoginUnchanged_LeavesAutoStartAlone()
    {
        var autoStart = AutoStart(supported: true, enabled: true);
        using var viewModel = CreateViewModel(autoStart);

        viewModel.SaveChanges();

        autoStart.DidNotReceive().Enable();
        autoStart.DidNotReceive().Disable();
    }

    [Test]
    public void IsMidnightExpressInstalled_WhenPackMissing_IsFalse()
    {
        using var viewModel = CreateViewModelWithPacks("Default");

        Assert.That(viewModel.IsMidnightExpressInstalled, Is.False);
    }

    [TestCase("Midnight Express")]
    [TestCase("midnight express")]
    public void IsMidnightExpressInstalled_WhenPackInstalled_IsTrue(string packName)
    {
        using var viewModel = CreateViewModelWithPacks("Default", packName);

        Assert.That(viewModel.IsMidnightExpressInstalled, Is.True);
    }

    [Test]
    public async Task AddSkinPackAsync_WhenMidnightExpressImported_ReportsItInstalled()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        try
        {
            var packPath = Path.Combine(tempDir, "midnight express.skinpack");
            var pack = new SkinPack("Midnight Express", "", Version.Parse("1.2.0"), new Skin("skin.json", "Marine", ""));
            using (var archive = System.IO.Compression.ZipFile.Open(packPath, System.IO.Compression.ZipArchiveMode.Create))
            {
                WriteEntry(archive, "skinpack.json", JsonSerializer.Serialize(pack, SkinPackJsonContext.Default.SkinPack));
                WriteEntry(archive, "skin.json", SkinJson);
            }

            var dialogService = new TestDialogService { OpenFileResult = packPath };
            using var viewModel = CreateViewModelWithPacks(dialogService, "Default");
            var changed = new List<string?>();
            viewModel.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

            await viewModel.AddSkinPackAsync();

            Assert.That(viewModel.IsMidnightExpressInstalled, Is.True);
            Assert.That(changed, Does.Contain(nameof(SettingsViewModel.IsMidnightExpressInstalled)));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    private static void WriteEntry(System.IO.Compression.ZipArchive archive, string name, string content)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name).Open());
        writer.Write(content);
    }

    private static SettingsViewModel CreateViewModelWithPacks(params string[] packNames) =>
        CreateViewModelWithPacks(new TestDialogService(), packNames);

    private static SettingsViewModel CreateViewModelWithPacks(TestDialogService dialogService, params string[] packNames)
    {
        var files = new Dictionary<string, string>
        {
            ["skinpacks.json"] = JsonSerializer.Serialize(packNames.Select((_, i) => $"pack_{i}").ToArray()),
        };
        for (var i = 0; i < packNames.Length; i++)
        {
            var pack = new SkinPack(packNames[i], "", Version.Parse("1.0.0"), new Skin("skin.json", "Skin", ""));
            files[$"pack_{i}/skinpack.json"] = JsonSerializer.Serialize(pack, SkinPackJsonContext.Default.SkinPack);
            files[$"pack_{i}/skin.json"] = SkinJson;
        }

        var skinPacks = new SkinPackCollection(new FakeFileReader(files), Substitute.For<IFileWriter>(), [typeof(object)]);
        var settings = Substitute.For<ISettings>();
        settings.SelectedSkinpack.Returns(packNames[0]);
        settings.SelectedSkin.Returns("Skin");
        return new SettingsViewModel(settings, skinPacks, dialogService);
    }
}
