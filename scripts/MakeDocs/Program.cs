using System.Text;
using System.Xml.Serialization;

// See https://aka.ms/new-console-template for more information

GenerateDocs();

void GenerateDocs()
{
    var members = LoadDocsFile(@"src/CodeMade.Graphics/CodeMade.Graphics.xml");
    if (!Directory.Exists("docs"))
    {
        Directory.CreateDirectory("docs");
    }

    Console.WriteLine(Path.GetFullPath("./"));
    Console.WriteLine($"{members.Count} annotations found.");

    var classes = members.Where(x => x.Type == "T").ToList();
    var allProps = members.Where(x => x.Type == "P").ToList();

    string[] ignoredClasses =
    [
        "T:CodeMade.Graphics.Timed.TimedLayer", "T:CodeMade.Graphics.Timed.TimedText.TimedText", "T:CodeMade.Graphics.FontCache",
        "T:CodeMade.Graphics.DisposableWrapper`1"
    ];

    foreach (var cls in classes)
    {
        if (ignoredClasses.Contains(cls.Name))
        {
            continue;
        }

        Console.WriteLine(cls.Name);

        var md = new StringBuilder();
        md.AppendLine($"# {cls.ClassName}");
        md.AppendLine();
        md.AppendLine(cls.SanitizedSummary);

        if (cls.See != null)
        {
            var references = cls.See.Select(see =>
            {
                var reference = members.First(x => x.Name == see.To);
                return $"[{reference.ClassName}]({reference.ClassName}.md)";
            });

            md.AppendLine($"See {string.Join(", ", references)}");
        }

        WriteProperties(members, allProps, cls, md);

        if (!string.IsNullOrWhiteSpace(cls.Example))
        {
            md.AppendLine();
            md.AppendLine("---");
            md.AppendLine();
            md.AppendLine("## Example");
            md.AppendLine();
            md.AppendLine("```json");
            md.Append(cls.SanitizedExample);
            md.AppendLine("```");
        }

        var fileName = $"docs/{cls.ClassName}.md";
        Console.WriteLine($"Writing: {fileName}");
        File.WriteAllText(fileName, md.ToString());
    }

}

static List<Member> LoadDocsFile(string xmlFile)
{
    using var fs = File.OpenRead(xmlFile);
    var serializer = new XmlSerializer(typeof(XmlDoc));
    var doc = (XmlDoc)serializer.Deserialize(fs)!;
    return doc.Members;
}

static void WriteProperties(IReadOnlyCollection<Member> members, IEnumerable<Member> allProps,
    Member cls, StringBuilder md, bool header = true)
{
    var ignoredProperties = new[] { "Bounds" };
    var props = allProps.Where(p => p.ClassName == cls.ClassName && !ignoredProperties.Contains(p.PropertyName)).ToArray();
    if (props.Any())
    {
        if (header)
        {
            md.AppendLine();
            md.AppendLine("## Properties");
            header = false;
        }

        foreach (var prop in props)
        {   
            md.AppendLine($"### {prop.PropertyName}");
            md.AppendLine();
            md.AppendLine(prop.SanitizedSummary);
            md.AppendLine();

            if (prop.See != null)
            {
                var references = prop.See.Select(see =>
                {
                    var reference = members.First(x => x.Name == see.To);
                    return $"[{reference.ClassName}]({reference.ClassName}.md)";
                });

                md.AppendLine($"See {string.Join(", ", references)}");
            }
        }
    }

    if (cls.Inherits != null)
    {
        var parent = members.FirstOrDefault(x => x.Name == cls.Inherits.To);
        if(parent != null)
        {
            var propNames = props.Select(x => x.PropertyName).ToArray();
            WriteProperties(members, allProps.Where(p=> !propNames.Contains(p.PropertyName)), parent, md, header);
        }
    }
}


public class Reference
{
    [XmlAttribute("cref")]
    public string To { get; set; } = null!;
}

public class Member
{
    [XmlAttribute("name")]
    public string Name { get; set; } = null!;

    [XmlElement("summary")]
    public string? Summary { get; set; }

    [XmlElement("example")]
    public string? Example { get; set; }

    [XmlElement("see")]
    public Reference[]? See { get; set; }

    [XmlElement("inheritdoc")]
    public Reference? Inherits { get; set; }

    public string Type => Name.Split(':')[0];

    public string ClassName
    {
        get
        {
            var typeClass = Name.Split(':');
            var classSplit = typeClass[1].Split('.');
            return typeClass[0] switch
            {
                "T" => classSplit[^1],
                "P" => classSplit[^2],
                _ => throw new NotImplementedException()
            };
        }
    }

    public string SanitizedSummary => BaseLineString(Summary);

    public string SanitizedExample => BaseLineString(Example);

    private static string BaseLineString(string? text, int minSpaces = 0)
    {
        if (text == null) return string.Empty;
        var prepend = new String(' ', minSpaces);
        var lines = text.Split("\r\n".ToCharArray()).Skip(1).ToArray();
        if (lines.Length == 1)
        {
            return prepend + text.TrimStart();
        }

        StringBuilder sbLines = new StringBuilder();
        var spaces = lines[0].TakeWhile(Char.IsWhiteSpace).Count();
        foreach (var line in lines)
        {
            sbLines.AppendLine(prepend + line.Substring(spaces));
        }

        return sbLines.ToString();
    }

    public string PropertyName
    {
        get
        {
            if(Type == "P")
            {
                return Name.Split('.').Last();
            }

            return "";
        }
    }
}

[XmlRoot("doc")]
public class XmlDoc
{
    [XmlArray("members")]
    [XmlArrayItem("member")]
    public List<Member> Members { get; set; } = null!;
}