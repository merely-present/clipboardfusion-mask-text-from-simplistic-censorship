# ClipboardFusion Macro - Homoglyph Code Point Converter

This is a ClipboardFusion macro that replaces characters of the given text with their homoglyphs where fitting homoglyphs are available.

Homoglyphs are characters that look similar visually but have different Unicode code points. This reduces friction where simplistic exact character match patterns are used.

This macro avoids replacements where homoglyphs were deemed notably visually different in common usages at first glance, such as is the case with the letter "h". This targets predominantly Latin letters, Arabic numerals, and common symbols in English text.

## Usage

1. Copy the text you want to convert to the clipboard or launch the macro from  `Clipboard Manager`.
2. Run the macro, which will convert the given text to its homoglyph-converted form and place the result back on the clipboard.
3. Paste the converted text wherever it is needed.

## ClipboardFusion Configuration Details

- **Name**

    `Standard Text to Homoglyph Code Point Converter`

- **Description**

    `Edits given text by replacing characters with their homoglyphs where fitting homoglyphs are available. This reduces friction where simplistic exact character match patterns are used.`

## Homoglyph Sources

- [IronGeek's Homoglyph List](https://www.irongeek.com/homoglyph-attack-generator.php?)
- [StevenACoffman's Homoglyph List Gist](https://gist.github.com/StevenACoffman/a5f6f682d94e38ed804182dc2693ed4b)

## Build System & Testing

Due to the limitations of ClipboardFusion where macros run as single standalone C# files without a traditional project structure, we use a simple custom build process.

- **`src/main.template.cs`**

    The core C# template for the macro.

- **`scripts/build.js`**

    A Node.js script that parses the homoglyph definitions from `references/homoglyphs.jsonc`, strips comments, formats them as a C# dictionary, and injects them into the `/* __HOMOGLYPH_REPLACEMENTS__ */` marker in the template. The final code is written to `output/main.cs`.

- **Testing**

    We use a dependency-free built-in C# testing methodology. The `tests/ConverterTests` console application mocks the ClipboardFusion API (so we can compile the standalone macro) and runs custom assertion testing against `output/main.cs`.

To build and test the project locally, ensure you have Node.js and the .NET SDK installed, then run:

```bash
npm run test
```

Which will trigger the build script and execute the standalone test runner.

## Dependencies

This was built and tested with:

- Node.js v26.2.0
- .NET SDK v10.0
- ClipboardFusion Pro v6.3
