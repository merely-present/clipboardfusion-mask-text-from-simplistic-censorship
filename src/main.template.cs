using System.Text;
using System.Collections.Generic;

/// <summary>
/// Helper class for ClipboardFusion macro execution.
/// </summary>
public static class ClipboardFusionHelper
{
    private static readonly Dictionary<string, string> HomoglyphReplacements = new Dictionary<string, string>
    {
/* __HOMOGLYPH_REPLACEMENTS__ */
    };

    /// <summary>
    /// The entry point for the ClipboardFusion macro.
    /// </summary>
    public static string? ProcessText(string? inputText)
    {
        if (string.IsNullOrEmpty(inputText))
        {
            return null;
        }

        return ConvertText(inputText);
    }

    /// <summary>
    /// Replaces characters in the input text with their homoglyph equivalents.
    /// </summary>
    /// <param name="inputText">The text to be converted.</param>
    /// <returns>The converted text with characters replaced with their
    /// homoglyphs where possible.</returns>
    public static string? ConvertText(string inputText)
    {
        /* StringBuilder to hold the resulting string */
        StringBuilder resultBuilder = new StringBuilder(inputText.Length);

        // We iterate by string indexing or enuemrating. Since some characters may be surrogates,
        // it's safer to use StringInfo to iterate over text elements.
        System.Globalization.StringInfo stringInformation = new System.Globalization.StringInfo(inputText);
        int totalElements = stringInformation.LengthInTextElements;

        for (int elementIndex = 0; elementIndex < totalElements; elementIndex++)
        {
            string currentCharacter = stringInformation.SubstringByTextElements(elementIndex, 1);
            if (HomoglyphReplacements.TryGetValue(currentCharacter, out string? replacementCharacter) && replacementCharacter != null)
            {
                resultBuilder.Append(replacementCharacter);
            }
            else
            {
                // Try lowercased version if not found directly
                string lowerCharacter = currentCharacter.ToLowerInvariant();
                if (HomoglyphReplacements.TryGetValue(lowerCharacter, out string? lowerReplacementCharacter) && lowerReplacementCharacter != null)
                {
                    resultBuilder.Append(lowerReplacementCharacter);
                }
                else
                {
                    resultBuilder.Append(currentCharacter);
                }
            }
        }

        return resultBuilder.ToString();
    }
}
