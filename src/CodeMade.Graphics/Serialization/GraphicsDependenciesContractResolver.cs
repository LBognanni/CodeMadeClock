using System;
using Newtonsoft.Json.Serialization;

namespace CodeMade.Graphics;

class GraphicsDependenciesContractResolver : DefaultContractResolver
{
    private IFileReader _fileReader;
    private readonly IFontCache _fontCache;

    public GraphicsDependenciesContractResolver(IFileReader fileReader, IFontCache fontCache)
    {
        _fileReader = fileReader;
        _fontCache = fontCache;
    }

    private JsonObjectContract? TryResolveContract(Type destType, params (Type, object)[] desiredInjections)
    {
        var constructor = destType.GetConstructor(desiredInjections.Select(t => t.Item1).ToArray());
        if (constructor != null)
        {
            var contract = base.CreateObjectContract(destType);
            contract.DefaultCreator = () => Activator.CreateInstance(destType, desiredInjections.Select(x => x.Item2).ToArray())!;
            return contract;
        }

        return null;
    }

    protected override JsonObjectContract CreateObjectContract(Type objectType)
    {
        (Type, object)[][] combinations = [
            [(typeof(IFileReader), _fileReader)],
            [(typeof(IFileReader), _fileReader), (typeof(IFontCache), _fontCache)],
            [(typeof(IFontCache), _fontCache)],
            [(typeof(IFontCache), _fontCache), (typeof(IFileReader), _fileReader)],
        ];

        foreach (var injection in combinations)
        {
            var contract = TryResolveContract(objectType, injection);
            if (contract != null)
                return contract;
        }

        return base.CreateObjectContract(objectType);
    }
}

