using System;
using System.Text;
using System.Collections.Generic;

/// <summary>
/// Helper class for ClipboardFusion macro execution.
/// </summary>
public static class ClipboardFusionHelper
{
    private static readonly Dictionary<string, string> HomoglyphReplacements = new Dictionary<string, string>
    {
            { "0", "0" },
            { "1", "1" },
            { "2", "2" },
            { "3", "3" },
            { "4", "4" },
            { "5", "5" },
            { "6", "6" },
            { "7", "7" },
            { "8", "8" },
            { "9", "9" },
            { " ", "ᅟ" },
            { "!", "ǃ" },
            { "\"", "″" },
            { "$", "＄" },
            { "%", "％" },
            { "&", "＆" },
            { "'", "＇" },
            { "(", "（" },
            { ")", "）" },
            { "*", "＊" },
            { "+", "＋" },
            { ",", "‚" },
            { "-", "‐" },
            { ".", "․" },
            { "/", "／" },
            { ":", "꞉" },
            { ";", ";" },
            { "<", "＜" },
            { "=", "＝" },
            { ">", "＞" },
            { "?", "？" },
            { "@", "＠" },
            { "[", "［" },
            { "\\", "＼" },
            { "]", "］" },
            { "^", "＾" },
            { "_", "＿" },
            { "`", "｀" },
            { "a", "а" },
            { "b", "Ь" },
            { "c", "ϲ" },
            { "d", "ԁ" },
            { "e", "е" },
            { "f", "f" },
            { "g", "ɡ" },
            { "h", "h" },
            { "i", "і" },
            { "j", "ј" },
            { "k", "k" },
            { "l", "ⅼ" },
            { "m", "ⅿ" },
            { "n", "n" },
            { "o", "ο" },
            { "p", "р" },
            { "q", "q" },
            { "r", "r" },
            { "s", "ѕ" },
            { "t", "τ" },
            { "u", "υ" },
            { "v", "ν" },
            { "w", "ѡ" },
            { "x", "х" },
            { "y", "у" },
            { "z", "z" },
            { "{", "｛" },
            { "|", "ǀ" },
            { "}", "｝" },
            { "~", "⁓" },
            { "ß", "ß" },
            { "ä", "ӓ" },
            { "ö", "ӧ" },
            { "A", "Α" },
            { "B", "В" },
            { "C", "Ϲ" },
            { "D", "D" },
            { "E", "Ε" },
            { "F", "Ϝ" },
            { "G", "Ԍ" },
            { "H", "Η" },
            { "I", "Ι" },
            { "J", "Ј" },
            { "K", "К" },
            { "L", "Ⅼ" },
            { "M", "М" },
            { "N", "Ν" },
            { "O", "Օ" },
            { "P", "Ρ" },
            { "Q", "Ⴍ" },
            { "R", "Ꮢ" },
            { "S", "Ѕ" },
            { "T", "Τ" },
            { "U", "Ս" },
            { "V", "Ѵ" },
            { "W", "ѡ" },
            { "X", "Х" },
            { "Y", "Υ" },
            { "Z", "Ζ" }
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
    /// <returns>The converted text with homoglyphs replaced.</returns>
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
