using System.Text.Json;
using System.Text.Json.Serialization;
using CodeMade.Graphics.Serialization;

namespace CodeMade.ClockLib.SkinPacks;

public class SkinPack
{
    private readonly Type[] _knownTypes;


    public IReadOnlyList<Skin> Skins { get; }

    public string? Name { get; set; }
    public string? Description { get; set; }
    public Version? Version { get; set; }

    public SkinPack(params Type[] knownTypes)
    {
        _knownTypes = knownTypes;
        Skins = new List<Skin>();
    }

    internal SkinPack(string name, string description, Version version, params Skin[] skins)
    {
        Name = name;
        Description = description;
        Version = version;
        Skins = skins;
        _knownTypes = [];
    }

    public static SkinPack Load(string path, params Type[] knownTypes) => Load(new FileReader(path), knownTypes);

    public static SkinPack Load(IFileReader fileReader, params Type[] knownTypes)
    {
        const string skinPackFileName = "skinpack.json";

        if(!fileReader.FileExists(skinPackFileName))
        {
            throw new EntryPointNotFoundException("File skinpack.json is missing in container.");
        }

        var skinPack = new SkinPack(knownTypes);
        PopulateFrom(fileReader.GetString(skinPackFileName), skinPack);

        skinPack.LoadSkins(fileReader, new FontCache(fileReader));

        skinPack.Verify();

        return skinPack;
    }

    internal static void PopulateFrom(string json, SkinPack target)
    {
        var data = JsonSerializer.Deserialize(json, SkinPackJsonContext.Default.SkinPackData);
        if (data == null) return;

        target.Name = data.Name ?? target.Name;
        target.Description = data.Description ?? target.Description;
        target.Version = data.Version ?? target.Version;
        if (data.Skins != null)
        {
            var list = (List<Skin>)target.Skins;
            list.Clear();
            list.AddRange(data.Skins);
        }
    }

    private void LoadSkins(IFileReader fileReader, IFontCache fontCache)
    {
        foreach(var skin in Skins)
        {
            skin.Load(fileReader, fontCache, _knownTypes);
        }
    }

    internal void Verify()
    {
        foreach(var skin in Skins)
        {
            if(skin.Canvas == null)
            {
                throw new ValidationFailedException($"Could not load skin file {skin.Definition} for {skin.Name}");
            }
        }
    }

    public class ValidationFailedException : Exception
    {
        public ValidationFailedException(string message) : base(message)
        {
        }
    }
}

internal class SkinPackData
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Version? Version { get; set; }
    public List<Skin>? Skins { get; set; }
}

[JsonSourceGenerationOptions(AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip)]
[JsonSerializable(typeof(SkinPackData))]
[JsonSerializable(typeof(SkinPack))]
internal partial class SkinPackJsonContext : JsonSerializerContext
{
}
