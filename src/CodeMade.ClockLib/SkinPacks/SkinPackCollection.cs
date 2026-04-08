using System.Text.Json;
using System.Text.Json.Serialization;
using CodeMade.Graphics.Serialization;

namespace CodeMade.ClockLib.SkinPacks;

public class SkinPackCollection
{
    private const string SkinpacksIndex = "skinpacks.json";
    private readonly IFileWriter _fileWriter;
    private readonly Type[] _knownTypes;

    internal IDictionary<string, SkinPack> Packs { get; }

    public SkinPackCollection(IFileReader fileReader, IFileWriter fileWriter, Type[] knownTypes)
    {
        Packs = new Dictionary<string, SkinPack>();
        _fileWriter = fileWriter;
        _knownTypes = knownTypes;
        var indexOptions = JsonDefaults.CreateOptions();
        indexOptions.TypeInfoResolver = SkinPackCollectionJsonContext.Default;
        var skinPacks = JsonSerializer.Deserialize<string[]>(fileReader.GetString(SkinpacksIndex), indexOptions) ??
                        throw new Exception("Skinpack index is empty or not valid json");

        if (skinPacks.Length == 0)
        {
            throw new Exception("No skinpacks found.");
        }

        foreach (var pack in skinPacks)
        {
            if (fileReader.PackExists(pack))
            {
                Console.WriteLine($"Loading pack {pack}");
                Packs.Add(pack, SkinPack.Load(fileReader.GetPack(pack), knownTypes));
            }
            else
            {
                Console.WriteLine($"Skipping pack {pack} because it doesn't exist.");
            }
        }
    }

    public SkinPack? Find(string name) =>
        Packs.FirstOrDefault(p => (p.Value?.Name?.Equals(name, StringComparison.OrdinalIgnoreCase) ?? false) || p.Key.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;

    public IEnumerable<string> PackNames => Packs.Where(p => !string.IsNullOrEmpty(p.Value?.Name)).Select(p => p.Value.Name!);

    public Skin DefaultSkin => Packs.First().Value.Skins.First();

    public static SkinPackCollection Load(string localUserSkinPacksFolder, string fallbackPath, Type[] knownTypes)
    {
        var writer = new FileWriter(localUserSkinPacksFolder);
        if(!File.Exists(Path.Combine(localUserSkinPacksFolder, SkinpacksIndex)))
        {
            FileWriter.CopyFolder(fallbackPath, Path.Combine(localUserSkinPacksFolder, "default"));
            writer.Write(SkinpacksIndex, "[\"default\"]");
        }
        else
        {
            ImportDefaultSkinpack(fallbackPath, Path.Combine(localUserSkinPacksFolder, "default"), knownTypes);
        }

        return new SkinPackCollection(new CombinedFileReader(localUserSkinPacksFolder), writer, knownTypes);
    }

    private static void ImportDefaultSkinpack(string fallbackPath, string localPath, Type[] knownTypes)
    {
        var fallbackFileReader = new FileReader(fallbackPath);
        var localFileReader = new FileReader(localPath);
        var fallbackSP = LoadSkinPackMetadata(fallbackFileReader);
        var localSP = LoadSkinPackMetadata(localFileReader);
        if (fallbackSP.Version > localSP.Version)
        {
            FileWriter.CopyFolder(fallbackPath, localPath);
        }
    }

    private static SkinPack LoadSkinPackMetadata(FileReader reader)
    {
        var sp = new SkinPack();
        SkinPack.PopulateFrom(reader.GetString("skinpack.json"), sp);
        return sp;
    }

    internal void Import(IFileReader fileReader, string packFileName)
    {
        if(!fileReader.FileExists(packFileName))
        {
            throw new FileNotFoundException($"File {packFileName} does not exist.");
        }

        var packFileReader = fileReader.GetPack(packFileName);
        var pack = SkinPack.Load(packFileReader, _knownTypes);

        var installedPack = Packs.FirstOrDefault(p => p.Value.Name == pack.Name);
        if (installedPack.Key != null)
        {
            if (pack.Version > installedPack.Value.Version)
            {
                Packs.Remove(installedPack.Key);
                Packs.Add(packFileName, pack);
                _fileWriter.ReplacePack(installedPack.Key, fileReader.Resolve(packFileName));
            }
            else
            {
                throw new DuplicatePackException($"A skin pack named {pack.Name} has already been imported.");
            }
        }
        else
        {
            _fileWriter.Import(fileReader.Resolve(packFileName));
            Packs.Add(packFileName, pack);
        }

        _fileWriter.Write(SkinpacksIndex, JsonSerializer.Serialize(Packs.Keys.ToArray(), SkinPackCollectionJsonContext.Default.StringArray));
    }

    public class DuplicatePackException : Exception
    {
        public DuplicatePackException(string message): base(message) { }
    }
}

[JsonSerializable(typeof(string[]))]
internal partial class SkinPackCollectionJsonContext : JsonSerializerContext
{
}
