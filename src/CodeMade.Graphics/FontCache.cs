using SkiaSharp;
using System.Runtime.InteropServices;

namespace CodeMade.Graphics;

/// <summary>
/// A cache for SKTypeface objects that prevents reloading the same fonts multiple times
/// and manages proper disposal of resources. Includes cross-platform font fallback mapping.
/// </summary>
public class FontCache : IDisposable, IFontCache
{
    private readonly Dictionary<string, SKTypeface> _fontCache = new();
    private bool _disposed = false;
    private IFileReader _fileReader;

    public FontCache(IFileReader fileReader)
    {
        _fileReader = fileReader;
    }

    /// <summary>
    /// Mapping of Windows/web-safe font names to Linux font equivalents.
    /// This ensures fonts work across platforms by providing appropriate fallbacks.
    /// </summary>
    private static readonly Dictionary<string, string> WindowsToLinuxFontMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Serif fonts
        ["Times New Roman"] = "Liberation Serif",
        ["Times"] = "Liberation Serif", 
        ["Georgia"] = "Liberation Serif",
        
        // Sans-serif fonts
        ["Arial"] = "Liberation Sans",
        ["Helvetica"] = "Liberation Sans",
        ["Verdana"] = "DejaVu Sans",
        ["Tahoma"] = "DejaVu Sans",
        ["Trebuchet MS"] = "DejaVu Sans",
        ["Arial Black"] = "Liberation Sans",
        ["Impact"] = "Liberation Sans",
        
        // Monospace fonts
        ["Courier New"] = "Liberation Mono",
        ["Courier"] = "Liberation Mono",
        ["Consolas"] = "DejaVu Sans Mono",
        ["Monaco"] = "DejaVu Sans Mono",
        
        // Decorative fonts
        ["Comic Sans MS"] = "DejaVu Sans",
        ["Papyrus"] = "DejaVu Sans",
        
        // System fonts
        ["MS Sans Serif"] = "Liberation Sans",
        ["MS Serif"] = "Liberation Serif",
        ["System"] = "Liberation Sans"
    };

    /// <summary>
    /// Mapping of Windows/web-safe font names to macOS font equivalents.
    /// </summary>
    private static readonly Dictionary<string, string> WindowsToMacOSFontMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Serif fonts
        ["Times New Roman"] = "Times",
        ["Times"] = "Times",
        ["Georgia"] = "Georgia",

        // Sans-serif fonts
        ["Arial"] = "Helvetica Neue",
        ["Helvetica"] = "Helvetica Neue",
        ["Verdana"] = "Verdana",
        ["Tahoma"] = "Helvetica Neue",
        ["Trebuchet MS"] = "Helvetica Neue",
        ["Arial Black"] = "Helvetica Neue",
        ["Impact"] = "Helvetica Neue",

        // Monospace fonts
        ["Courier New"] = "Menlo",
        ["Courier"] = "Menlo",
        ["Consolas"] = "Menlo",
        ["Monaco"] = "Monaco",

        // Decorative fonts
        ["Comic Sans MS"] = "Helvetica Neue",
        ["Papyrus"] = "Helvetica Neue",

        // System fonts
        ["MS Sans Serif"] = "Helvetica Neue",
        ["MS Serif"] = "Times",
        ["System"] = ".AppleSystemUIFont"
    };

    /// <summary>
    /// Mapping of generic font family names to platform-specific font names.
    /// Used on non-Linux platforms where generic families need explicit mapping.
    /// </summary>
    private static readonly Dictionary<string, string> GenericFamilyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["serif"] = "Times New Roman",
        ["sans-serif"] = "Arial",
        ["monospace"] = "Courier New",
    };

    /// <summary>
    /// Gets a typeface by family name from the system fonts.
    /// On Linux, automatically maps Windows/web-safe font names to available Linux equivalents.
    /// </summary>
    /// <param name="familyName">The name of the font family (e.g., "Times New Roman", "Arial")</param>
    /// <returns>The cached or newly loaded SKTypeface</returns>
    public SKTypeface GetTypeface(string familyName)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(FontCache));

        if (string.IsNullOrWhiteSpace(familyName))
            throw new ArgumentException("Family name cannot be null or empty", nameof(familyName));

        var cacheKey = $"family:{familyName}";
        
        if (_fontCache.TryGetValue(cacheKey, out var cachedTypeface))
        {
            return cachedTypeface;
        }

        var typeface = LoadTypefaceWithFallback(familyName);
        _fontCache[cacheKey] = typeface;
        return typeface;
    }

    /// <summary>
    /// Loads a typeface with platform-specific fallback handling.
    /// </summary>
    /// <param name="fontName">The requested font family name</param>
    /// <returns>A valid SKTypeface, falling back to system defaults if necessary</returns>
    private static SKTypeface LoadTypefaceWithFallback(string fontName)
    {
        var fontNameToLoad = fontName;
        var style = SKFontStyle.Normal;
        if (fontNameToLoad.EndsWith(" Bold", StringComparison.Ordinal))
        {
            style = SKFontStyle.Bold;
            fontNameToLoad = fontNameToLoad.Substring(0, fontNameToLoad.Length - " Bold".Length);
        }

        if (fontNameToLoad.EndsWith(" Italic", StringComparison.Ordinal))
        {
            style = SKFontStyle.Italic;
            fontNameToLoad = fontNameToLoad.Substring(0, fontNameToLoad.Length - " Italic".Length);
        }
        
        
        if (GenericFamilyMap.TryGetValue(fontName, out var specificFontName))
        {
            fontNameToLoad = specificFontName;
        }

        // On Linux, check if we should use a mapped font name instead
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) &&
                 WindowsToLinuxFontMap.TryGetValue(fontNameToLoad, out var linuxFontName))
        {
            fontNameToLoad = linuxFontName;
        }

        // On macOS, check if we should use a mapped font name
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX) &&
            WindowsToMacOSFontMap.TryGetValue(fontNameToLoad, out var macOSFontName))
        {
            fontNameToLoad = macOSFontName;
        }

        // Try to load the font
        var typeface = SKTypeface.FromFamilyName(fontNameToLoad, style);
        if (IsValidTypeface(typeface, fontNameToLoad))
        {
            return typeface;
        }
        typeface?.Dispose();

        return SKTypeface.Default;
    }

    /// <summary>
    /// Checks if a typeface is valid and actually represents the requested font family.
    /// </summary>
    /// <param name="typeface">The typeface to validate</param>
    /// <param name="expectedFamilyName">The expected font family name</param>
    /// <returns>True if the typeface is valid and matches the expected family</returns>
    private static bool IsValidTypeface(SKTypeface? typeface, string expectedFamilyName)
    {
        if (typeface == null)
            return false;

        // Check if SkiaSharp actually found the requested font by comparing family names
        // If the family name doesn't match, SkiaSharp fell back to a default font
        var actualFamilyName = typeface.FamilyName;
        return !string.IsNullOrEmpty(actualFamilyName) && 
               actualFamilyName.Equals(expectedFamilyName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets a typeface by loading from a font file (.ttf, .otf, etc.).
    /// </summary>
    /// <param name="fontFilePath">The path to the font file</param>
    /// <returns>The cached or newly loaded SKTypeface</returns>
    public SKTypeface GetTypefaceFromFile(string fontFilePath)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(FontCache));

        if (string.IsNullOrWhiteSpace(fontFilePath))
            throw new ArgumentException("Font file path cannot be null or empty", nameof(fontFilePath));

        var cacheKey = $"file:{fontFilePath}";
        if (_fontCache.TryGetValue(cacheKey, out var cachedTypeface))
        {
            return cachedTypeface;
        }
        
        using var fontStream = _fileReader.GetFileContents(fontFilePath);
        var typeface = SKTypeface.FromStream(fontStream) ?? throw new InvalidOperationException($"Failed to load font from file: {fontFilePath}");
        
        _fontCache[cacheKey] = typeface;
        return typeface;
    }

    /// <summary>
    /// Gets the number of cached fonts.
    /// </summary>
    internal int CachedFontCount => _fontCache.Count;

    /// <summary>
    /// Clears all cached fonts and disposes of their resources.
    /// </summary>
    public void ClearCache()
    {
        if (_disposed)
            return;

        foreach (var typeface in _fontCache.Values)
        {
            typeface?.Dispose();
        }
        
        _fontCache.Clear();
    }

    /// <summary>
    /// Disposes of all cached fonts and releases resources.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        ClearCache();
        _disposed = true;
    }
}
