using System.Globalization;
using System.Text.RegularExpressions;
using SkiaSharp;

namespace CodeMade.ClockLib.SkinPacks;

public class VariableReplacingFileReader : IFileReader
{
    private readonly IFileReader _inner;
    private readonly IDictionary<string, object> _variables;

    public VariableReplacingFileReader(IFileReader inner, IDictionary<string, object> variables)
    {
        _inner = inner;
        _variables = variables;
    }

    public bool FileExists(string fileName) => 
        _inner.FileExists(fileName);

    public string GetFontFile(string fontFile) =>
        _inner.GetFontFile(fontFile);

    public IFileReader GetPack(string pack) =>
        _inner.GetPack(pack);

    public string GetString(string fileName)
    {
        var regexes = _variables.Select(v => new { Regex = new Regex($"\\$\\b{v.Key}\\b"), Replace = v.Value }).ToList();
        var json = _inner.GetString(fileName);
        foreach(var regex in regexes)
        {
            // Skin files always use '.' as the decimal separator, whatever the user's culture.
            json = regex.Regex.Replace(json, Convert.ToString(regex.Replace, CultureInfo.InvariantCulture)!);
        }

        return json;
    }

    public SKBitmap LoadImage(string path) =>
        _inner.LoadImage(path);

    public bool PackExists(string pack) =>
        _inner.PackExists(pack);

    public string Resolve(string fileName) =>
        _inner.Resolve(fileName);

    public Stream GetFileContents(string fileName) =>
        _inner.GetFileContents(fileName);
}