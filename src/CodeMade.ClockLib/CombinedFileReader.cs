using SkiaSharp;

namespace CodeMade.ClockLib;

public class CombinedFileReader : IFileReader
{
    private FileReader _inner;

    public CombinedFileReader(string path)
    {
        _inner = new FileReader(path);
    }

    public bool FileExists(string fileName) => 
        _inner.FileExists(fileName);

    public string GetFontFile(string fontFile) => 
        _inner.GetFontFile(fontFile);

    public IFileReader GetPack(string pack)
    {
        if (pack.EndsWith(".skinpack", StringComparison.Ordinal))
        {
            return new ZipFileReader(Resolve(pack));
        }
        return _inner.GetPack(pack);
    }

    public string GetString(string fileName) => 
        _inner.GetString(fileName);

    public SKBitmap LoadImage(string path) =>
        _inner.LoadImage(path);

    public bool PackExists(string pack)
    {
        if (pack.EndsWith(".skinpack", StringComparison.Ordinal))
        {
            return _inner.FileExists(pack);
        }
        return _inner.PackExists(pack);
    }

    public string Resolve(string fileName) =>
        _inner.Resolve(fileName);

    public Stream GetFileContents(string fileName)
        => _inner.GetFileContents(fileName);
}
