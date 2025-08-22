
using SkiaSharp;

namespace CodeMade.Graphics;

public interface IFileReader
{
    bool FileExists(string fileName);
    string GetString(string fileName);
    SKBitmap LoadImage(string path);
    string GetFontFile(string fontFile);
    bool PackExists(string pack);
    IFileReader GetPack(string pack);
    string Resolve(string fileName);
    Stream GetFileContents(string fileName);
}
