using System.IO.Compression;
using SkiaSharp;

namespace CodeMade.ClockLib;

internal class ZipFileReader : IFileReader, IDisposable
{
    private ZipArchive _zipFile;
    private List<string> _filesToDelete;

    public ZipFileReader(string zipFileName)
    {
        _filesToDelete = new List<string>();
        _zipFile = ZipFile.OpenRead(zipFileName);
    }

    public void Dispose()
    {
        _filesToDelete?.ForEach(f => File.Delete(f));
        _zipFile?.Dispose();
    }

    public bool FileExists(string fileName) => 
        _zipFile.Entries.Any(e => e.FullName.Equals(fileName));

    public string GetFontFile(string fontFile)
    {
        var tempFile = Path.GetTempFileName();
        _filesToDelete.Add(tempFile);
        var entry = _zipFile.Entries.FirstOrDefault(x => x.Name.Equals(fontFile, StringComparison.OrdinalIgnoreCase));
        if (entry == null)
        {
            throw new FileNotFoundException($"Can't find font file {fontFile} in zip file");
        }

        entry.ExtractToFile(tempFile, true);
        return tempFile;
    }

    public IFileReader GetPack(string pack) =>
        throw new NotSupportedException("Reading a package from inside a ZipFile is not supported.");

    public string GetString(string fileName)
    {
        var entry = _zipFile.GetEntry(fileName);
        if (entry == null)
        {
            throw new FileNotFoundException($"Can't find text file {fileName} in zip file");
        }
        using var s = entry.Open();
        using var reader = new StreamReader(s);
        return reader.ReadToEnd();
    }

    public SKImage LoadImage(string path)
    {
        var entry = _zipFile.GetEntry(path);
        if (entry == null)
        {
            throw new FileNotFoundException($"Can't find image file {path} in zip file");
        }

        using var s = entry.Open();
        return SKImage.FromBitmap(SKBitmap.Decode(s));
    }

    public bool PackExists(string pack) => false;

    public string Resolve(string fileName) =>
        throw new NotSupportedException("Resolving is not supported in Zip files");

    public Stream GetFileContents(string fileName)
    {
        var entry = _zipFile.Entries.FirstOrDefault(x => x.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase));
        if (entry == null)
        {
            throw new FileNotFoundException($"Can't find file {fileName} in zip file");
        }

        return entry.Open();
    }
}