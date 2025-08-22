using CodeMade.Graphics;
using SkiaSharp;

namespace CodeMade.ClockLib.Tests.SkinPacks;

class FakeFileReader : IFileReader
{
    private readonly Dictionary<string, string> _files;

    public FakeFileReader(Dictionary<string, string> files)
    {
        _files = files;
    }
        
    public bool FileExists(string fileName) => _files.ContainsKey(fileName);

    public string GetString(string fileName) => _files[fileName];

    public SKBitmap LoadImage(string path)
    {
        throw new NotImplementedException();
    }

    public string GetFontFile(string fontFile)
    {
        throw new NotImplementedException();
    }

    public bool PackExists(string pack) => true;

    public IFileReader GetPack(string pack) =>
        new FakeFileReader(
            _files.Where(x => x.Key.StartsWith(pack))
            .ToDictionary(x => x.Key.Substring(pack.Length + 1), x => x.Value));

    public string Resolve(string fileName) => fileName;

    public Stream GetFileContents(string fileName)
    {
        throw new NotImplementedException();
    }
}