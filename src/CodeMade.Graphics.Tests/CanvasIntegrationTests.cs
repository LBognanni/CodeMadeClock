using CodeMade.Graphics.Timed;
using CodeMade.Graphics.Timed.TimedLayers;
using CodeMade.Graphics.Timed.TimedText;
using Moq;
using SkiaSharp;

namespace CodeMade.Graphics.Tests;

[TestFixture]
public class CanvasIntegrationTests
{
    [Test]
    public void Canvas_CompleteExample_ShouldRenderSuccessfully()
    {
        // Arrange - Create a canvas with some content
        var canvas = new Canvas(100, 100);
        
        // Create a layer with some offset and rotation
        var layer1 = new Layer
        {
            Offset = new Vertex(10, 10),
            Rotate = 45
        };
        
        // Create another layer
        var layer2 = new Layer
        {
            Offset = new Vertex(50, 50),
            Rotate = 0
        };
        
        canvas.Layers.Add(layer1);
        canvas.Layers.Add(layer2);

        // Act - Render to a bitmap
        using var bitmap = canvas.Draw(400);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(400));
        Assert.That(bitmap.Height, Is.EqualTo(400));
        
        // Verify scale factor calculation
        var scaleFactor = canvas.GetScaleFactor(400);
        Assert.That(scaleFactor, Is.EqualTo(4.0f).Within(0.001f));
    }

    [Test]
    public void Canvas_Load_WithAllPolymorphicTypes_ShouldDeserializeCorrectly()
    {
        // Arrange - JSON with NumbersLayer, TextShape, BitmapShape, HoursLayer, etc.
        const string json = @"{
    ""Width"": 101,
    ""Height"": 101,
    ""Layers"": [
        {
            ""$type"": ""GaussianBlurLayer"",
            ""BlurRadius"": 1,
            ""Shapes"": [
                {
                    ""$type"": ""CircleShape"",
                    ""Position"": { ""X"": 50, ""Y"": 50 },
                    ""Radius"": 47,
                    ""Color"": ""#0008""
                }
            ]
        },
        {
            ""Shapes"": [
                {
                    ""$type"": ""DonutShape"",
                    ""Position"": { ""X"": 50, ""Y"": 50 },
                    ""Radius"": 48,
                    ""Color"": ""#eee"",
                    ""InnerRadius"": 44
                },
                {
                    ""$type"": ""TextShape"",
                    ""Text"": ""hello"",
                    ""FontName"": ""Arial"",
                    ""FontSize"": 6,
                    ""Color"": ""#fff"",
                    ""Centered"": true,
                    ""Position"": { ""X"": 50, ""Y"": 67 }
                },
                {
                    ""$type"": ""RectangleShape"",
                    ""Left"": 10,
                    ""Top"": 10,
                    ""Width"": 20,
                    ""Height"": 5,
                    ""Color"": ""red""
                },
                {
                    ""$type"": ""DeleteCircleShape"",
                    ""Position"": { ""X"": 50, ""Y"": 50 },
                    ""Radius"": 5
                },
                {
                    ""$type"": ""NumbersLayer"",
                    ""FontName"": ""Arial"",
                    ""FontSize"": 10,
                    ""Color"": ""#fff"",
                    ""Radius"": 35,
                    ""Offset"": { ""X"": 50, ""Y"": 50 }
                },
                {
                    ""$type"": ""BitmapShape"",
                    ""Path"": ""test.png"",
                    ""Left"": 6,
                    ""Top"": 6,
                    ""Width"": 86,
                    ""Height"": 86
                }
            ]
        },
        {
            ""$type"": ""RotateRepeatLayer"",
            ""RepeatRotate"": 30,
            ""RepeatCount"": 12,
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": [
                {
                    ""$type"": ""Shape"",
                    ""Color"": ""#aaa"",
                    ""Path"": ""0,-42 1.5,-40 0,-35 -1.5,-40""
                }
            ]
        },
        {
            ""$type"": ""HoursLayer"",
            ""Smooth"": true,
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": [
                {
                    ""$type"": ""Shape"",
                    ""Color"": ""#888"",
                    ""Path"": ""-1,6 -1,-20 1,-20 1,6""
                }
            ]
        },
        {
            ""$type"": ""MinutesLayer"",
            ""Smooth"": true,
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": []
        },
        {
            ""$type"": ""SecondsLayer"",
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": []
        },
        {
            ""$type"": ""BlinkLayer"",
            ""Shapes"": []
        },
        {
            ""$type"": ""SolidLayer"",
            ""BackgroundColor"": ""#000"",
            ""Shapes"": []
        },
        {
            ""$type"": ""HourText"",
            ""FontName"": ""Arial"",
            ""FontSize"": 12,
            ""Color"": ""#fff"",
            ""Position"": { ""X"": 50, ""Y"": 30 }
        },
        {
            ""$type"": ""MinuteText"",
            ""FontName"": ""Arial"",
            ""FontSize"": 12,
            ""Color"": ""#fff"",
            ""Position"": { ""X"": 50, ""Y"": 50 }
        },
        {
            ""$type"": ""SecondText"",
            ""FontName"": ""Arial"",
            ""FontSize"": 12,
            ""Color"": ""#fff"",
            ""Position"": { ""X"": 50, ""Y"": 70 }
        }
    ]
}";
        var mockFileReader = new Mock<IFileReader>();
        mockFileReader.Setup(r => r.GetString("test.json")).Returns(json);
        var fontCache = new FontCache(mockFileReader.Object);

        // Act
        var canvas = Canvas.Load("test.json", mockFileReader.Object, fontCache);

        // Assert
        Assert.That(canvas, Is.Not.Null);
        Assert.That(canvas.Width, Is.EqualTo(101));
        Assert.That(canvas.Layers, Has.Count.EqualTo(11));

        Assert.That(canvas.Layers[0], Is.TypeOf<GaussianBlurLayer>());
        Assert.That(canvas.Layers[1], Is.TypeOf<Layer>());
        Assert.That(canvas.Layers[1].Shapes[1], Is.TypeOf<TextShape>());
        Assert.That(canvas.Layers[1].Shapes[4], Is.TypeOf<NumbersLayer>());
        var bitmapShape = canvas.Layers[1].Shapes[5] as BitmapShape;
        Assert.That(bitmapShape, Is.Not.Null);
        Assert.That(bitmapShape!.Path, Is.EqualTo("test.png"));
        Assert.That(canvas.Layers[2], Is.TypeOf<RotateRepeatLayer>());
        Assert.That(canvas.Layers[3], Is.TypeOf<HoursLayer>());
        Assert.That(canvas.Layers[4], Is.TypeOf<MinutesLayer>());
        Assert.That(canvas.Layers[5], Is.TypeOf<SecondsLayer>());
        Assert.That(canvas.Layers[6], Is.TypeOf<BlinkLayer>());
        Assert.That(canvas.Layers[7], Is.TypeOf<SolidLayer>());
        Assert.That(canvas.Layers[8], Is.TypeOf<HourText>());
        Assert.That(canvas.Layers[9], Is.TypeOf<MinuteText>());
        Assert.That(canvas.Layers[10], Is.TypeOf<SecondText>());
    }

    [Test]
    public void Canvas_Load_WithLegacyTypeDiscriminators_ShouldDeserializeCorrectly()
    {
        // Arrange - JSON using old "CodeMade.Clock.TypeName, CodeMade.Clock" format
        const string json = @"{
    ""Width"": 100,
    ""Height"": 100,
    ""Layers"": [
        {
            ""$type"": ""CodeMade.Clock.GaussianBlurLayer, CodeMade.Clock"",
            ""BlurRadius"": 1,
            ""Shapes"": [
                {
                    ""$type"": ""CodeMade.Clock.CircleShape, CodeMade.Clock"",
                    ""Position"": { ""X"": 50, ""Y"": 50 },
                    ""Radius"": 40,
                    ""Color"": ""#000""
                }
            ]
        },
        {
            ""$type"": ""CodeMade.Clock.MinutesLayer, CodeMade.Clock"",
            ""Smooth"": true,
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": [
                {
                    ""$type"": ""CodeMade.Clock.Shape, CodeMade.Clock"",
                    ""Color"": ""#fff"",
                    ""Path"": ""-1,8 -1,-33 1,-33 1,8""
                }
            ]
        },
        {
            ""$type"": ""CodeMade.Clock.HoursLayer, CodeMade.Clock"",
            ""Smooth"": true,
            ""Offset"": { ""X"": 50, ""Y"": 50 },
            ""Shapes"": []
        }
    ]
}";
        var mockFileReader = new Mock<IFileReader>();
        mockFileReader.Setup(r => r.GetString("legacy.json")).Returns(json);
        var fontCache = new FontCache(mockFileReader.Object);

        // Act
        var canvas = Canvas.Load("legacy.json", mockFileReader.Object, fontCache);

        // Assert
        Assert.That(canvas.Layers, Has.Count.EqualTo(3));
        Assert.That(canvas.Layers[0], Is.TypeOf<GaussianBlurLayer>());
        Assert.That(canvas.Layers[0].Shapes[0], Is.TypeOf<CircleShape>());
        Assert.That(canvas.Layers[1], Is.TypeOf<MinutesLayer>());
        Assert.That(canvas.Layers[1].Shapes[0], Is.TypeOf<Shape>());
        Assert.That(canvas.Layers[2], Is.TypeOf<HoursLayer>());
    }

    [Test]
    public void Canvas_AspectRatioMaintenance_ShouldWorkCorrectly()
    {
        // Arrange - Create a rectangular canvas (2:1 aspect ratio)
        var canvas = new Canvas(200, 100);

        // Act - Create bitmap with width only (should maintain aspect ratio)
        using var bitmap = canvas.Draw(600);

        // Assert - Height should be calculated to maintain 2:1 ratio
        Assert.That(bitmap.Width, Is.EqualTo(600));
        Assert.That(bitmap.Height, Is.EqualTo(300)); // 600 * (100/200) = 300
    }


    [Test]
    public void Canvas_WithMultipleSolidLayers_ShouldRenderSuccessfully()
    {
        // Arrange - Create a canvas with multiple solid layers
        var canvas = new Canvas(100, 100);
        
        // Create multiple solid layers with different colors
        var redLayer = new SolidLayer("red");
        var blueLayer = new SolidLayer("#0000ff")
        {
            Offset = new Vertex(25, 25)
        };
        var greenLayer = new SolidLayer("#0f0")
        {
            Offset = new Vertex(50, 50),
            Rotate = 45
        };
        
        canvas.Layers.Add(redLayer);
        canvas.Layers.Add(blueLayer);
        canvas.Layers.Add(greenLayer);

        // Act - Render to a bitmap
        using var bitmap = canvas.Draw(300);

        // Assert
        Assert.That(bitmap, Is.Not.Null);
        Assert.That(bitmap.Width, Is.EqualTo(300));
        Assert.That(bitmap.Height, Is.EqualTo(300));
    }

}
