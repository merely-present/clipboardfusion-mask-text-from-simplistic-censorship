# ClipboardFusion Macro - Homoglyph Code Point Converter

Our goal is a macro that edits text from the clipboard, or which is choosen from the clipboard manager and replacing all normal characters that have visually similar homoglyph analogs with replacements from our lookup table to reduce friction with simplistic exact character pattern matching.

We will try the simple technique first of using the first item on the list, as those look the most like the original characters.

I imagine this can be done with a simple dictionary replacement over each char, or replacements over the whole string for each char.

## Environment

You will have no way to test the functionality of the Clipboard Fusion macros you write as Clipboard Fusion macros cannot be tested easily.

Dotnet has been installed on the system, so you can write the code in C# (like `dotnet run myscript.cs`), run tests against the text parsing functionality, and make a reasonable test suite for it.

Remember that ultimately the final output will be main.cs, one file, with everything as there is no importing, so either use a simple templating system or something else to ensure that all the code you write is in main.cs in the end, perhaps after a build process with the simplest tooling possible.

Nothing exotic or that is not well supported and popular.

You also have access to node.js, but this is a C# project, so you know...

## Expectations

The final code should be clean, efficient, and short.

Use of `references/homoglyphs.jsonc` as the bible for replacements, with the first in each array being the best match, and `clipboard-fusion-api-reference-2026-05-27.md` for Clipboard Fusion API usage.
