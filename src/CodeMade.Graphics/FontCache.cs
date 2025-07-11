using SkiaSharp;

namespace CodeMade.Graphics;

/// <summary>
/// A cache for SKTypeface objects that prevents reloading the same fonts multiple times
/// and manages proper disposal of resources.
/// </summary>
public class FontCache : IDisposable
{
    private readonly Dictionary<string, SKTypeface> _fontCache = new();
    private bool _disposed = false;

    /// <summary>
    /// Gets a typeface by family name from the system fonts.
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

        var typeface = SKTypeface.FromFamilyName(familyName);
        _fontCache[cacheKey] = typeface;
        return typeface;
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

        if (!File.Exists(fontFilePath))
            throw new FileNotFoundException($"Font file not found: {fontFilePath}");

        var cacheKey = $"file:{Path.GetFullPath(fontFilePath)}";
        
        if (_fontCache.TryGetValue(cacheKey, out var cachedTypeface))
        {
            return cachedTypeface;
        }

        using var fontStream = File.OpenRead(fontFilePath);
        var typeface = SKTypeface.FromStream(fontStream);
        
        if (typeface == null)
            throw new InvalidOperationException($"Failed to load font from file: {fontFilePath}");

        _fontCache[cacheKey] = typeface;
        return typeface;
    }

    /// <summary>
    /// Gets the number of cached fonts.
    /// </summary>
    public int CachedFontCount => _fontCache.Count;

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
