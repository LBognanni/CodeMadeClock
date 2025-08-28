using System.IO;
using SkiaSharp;

namespace CodeMade.Graphics;

public class FileReader : IFileReader
{
    private readonly string _path;

    public FileReader(string path) =>
        _path = path;

    public bool FileExists(string fileName) =>
        File.Exists(Resolve(fileName));

    public string GetFontFile(string fontFile) =>
        Resolve(fontFile);

    public IFileReader GetPack(string pack) =>
        new FileReader(Resolve(pack));

    public string GetString(string fileName) =>
        File.ReadAllText(Resolve(fileName));

    public SKBitmap LoadImage(string path)
    {
        using var ms = new MemoryStream(File.ReadAllBytes(Resolve(path)));
        return SKBitmap.Decode(ms);
    }

    public bool PackExists(string pack) =>
        Directory.Exists(Resolve(pack));

    public string Resolve(string fileName) =>
        Path.Combine(_path, fileName);

    public Stream GetFileContents(string fileName) =>
        File.OpenRead(Resolve(fileName));

    public string StartingPath => _path;
}
