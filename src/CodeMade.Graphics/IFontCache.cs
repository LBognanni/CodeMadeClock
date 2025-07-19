using SkiaSharp;

namespace CodeMade.Graphics;

public interface IFontCache: IDisposable
{
    /// <summary>
    /// Gets a typeface by family name from the system fonts.
    /// On Linux, automatically maps Windows/web-safe font names to available Linux equivalents.
    /// </summary>
    /// <param name="familyName">The name of the font family (e.g., "Times New Roman", "Arial")</param>
    /// <returns>The cached or newly loaded SKTypeface</returns>
    SKTypeface GetTypeface(string familyName);

    /// <summary>
    /// Gets a typeface by loading from a font file (.ttf, .otf, etc.).
    /// </summary>
    /// <param name="fontFilePath">The path to the font file</param>
    /// <returns>The cached or newly loaded SKTypeface</returns>
    SKTypeface GetTypefaceFromFile(string fontFilePath);

    /// <summary>
    /// Clears all cached fonts and disposes of their resources.
    /// </summary>
    void ClearCache();
}