using System.Text.Json;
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
}
