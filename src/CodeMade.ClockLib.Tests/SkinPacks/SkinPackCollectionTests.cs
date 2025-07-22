using System.Runtime.CompilerServices;
using CodeMade.ClockLib.SkinPacks;
using CodeMade.Graphics;
using Newtonsoft.Json;
using NSubstitute;

namespace CodeMade.ClockLib.Tests.SkinPacks;

[TestFixture]
public class SkinPackCollectionTests
{
    private IFileReader _fakeFileReader;
    private IFileWriter _mockFileWriter;
    private Type[] _knownTypes;


    [SetUp]
    public void SetUp()
    {
        var skinPack = new SkinPack("Test", "A test skin pack", Version.Parse("1.0.0"),
            new Skin("skin.json", "Skin1", "Skin 1"));

        const string simpleJson = @"{
    ""Width"": 101,
    ""Height"": 101,
    ""Layers"": [
        {
            ""Shapes"": [
                {
                    ""$type"": ""CircleShape"",
                    ""Position"": {
                        ""X"": 49,
                        ""Y"": 49
                    },
                    ""Radius"": 46,
                    ""Color"": ""90-#f268-#a048""
                }
            ]
        }
    ]
}";
        
        _fakeFileReader = new FakeFileReader(new Dictionary<string, string>()
        {
            ["pack_1/skinpack.json"] = JsonConvert.SerializeObject(skinPack),
            ["pack_1/skin.json"] = simpleJson,
            ["skinpacks.json"] = "[\"pack_1\"]"
        });
        _mockFileWriter = Substitute.For<IFileWriter>();
        _knownTypes = [typeof(object)];
    }

    [Test]
    public void Constructor_WithValidIndex_LoadsPacks()
    {
        // Act
        var collection = new SkinPackCollection(_fakeFileReader, _mockFileWriter, _knownTypes);

        // Assert - Constructor should not throw and object should be created
        Assert.That(collection, Is.Not.Null);
        Assert.That(collection.PackNames.Count(), Is.EqualTo(1));
        Assert.That(collection.PackNames.First(), Is.EqualTo("Test"));
        Assert.That(collection.DefaultSkin, Is.Not.Null);
        var skin = collection.Find("Test");
        Assert.That(skin, Is.Not.Null);
        Assert.That(skin.Skins.Count, Is.EqualTo(1));
        Assert.That(skin.Skins.First().Name, Is.EqualTo("Skin1"));
        
    }
}