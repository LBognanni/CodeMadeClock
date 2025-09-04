using System.IO.Compression;
using SkiaSharp;

namespace CodeMade.ClockLib;

public class ZipFileReader : IFileReader, IDisposable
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

    public SKBitmap LoadImage(string path)
    {
        var entry = _zipFile.GetEntry(path);
        if (entry == null)
        {
            throw new FileNotFoundException($"Can't find image file {path} in zip file");
        }

        // When reading directly from the zip file, SKBitmap will only read the first ~10kb for some reason
        // so we copy it into a memory stream first
        using var ms = new MemoryStream();
        using (var s = entry.Open())
        {
            s.CopyTo(ms);
            ms.Seek(0, SeekOrigin.Begin);
        }
        
        var bitmap = SKBitmap.Decode(ms);
        return bitmap;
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