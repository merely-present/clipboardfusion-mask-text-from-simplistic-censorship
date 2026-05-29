using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("Running tests...");
        
        TestConvertText_BasicMapping();
        TestConvertText_NoMappingFallback();
        TestConvertText_EmptyString();

        Console.WriteLine("All tests passed!\n");

        const string exampleText = """At 6:30 on May 7, Dr. Quentin Fox emailed Alice at alice.brown@example.com and wrote, "Pack my box with five dozen liquor jugs." Bob replied: sure; the fee was $5.00, 100% refundable, and salt & pepper were included, so I marked (draft), [backup], {archive}, and #42 in the log. Bob asked, "Really?" and I answered, "Absolutely!" I don't think the path was C:\\Users\\Ann\\Docs\\report.txt, but the formula was x_y^2+z*3/4=7, the comparison was 8<9 and 9>8, the separator was |, the temporary name was pre-release~old, and the command was `run`. Meanwhile, schön, Fußgänger, ä, ö, and ß appeared beside the names Alice, Bob, Charlie, Dave, Eve, Frank, Grace, Heidi, Ivan, Judy, Karl, Liam, Mallory, Nora, Olivia, Peggy, Quentin, Ruth, Sybil, Trent, Uma, Victor, Wendy, Xavier, Yvonne, and Zara.""";

        Console.WriteLine("Example Text:");
        Console.WriteLine(exampleText);
        Console.WriteLine("\nConverted Text:");
        Console.WriteLine(ClipboardFusionHelper.ConvertText(exampleText));
    }

    static void TestConvertText_BasicMapping()
    {
        // 'P' maps to 'Ρ'
        // '!' maps to 'ǃ'
        AssertEqual("Ρ", ClipboardFusionHelper.ConvertText("P"));
        AssertEqual("ǃ", ClipboardFusionHelper.ConvertText("!"));
    }
    
    static void TestConvertText_NoMappingFallback()
    {
        // Characters without mapping should remain unchanged
        AssertEqual("😊", ClipboardFusionHelper.ConvertText("😊")); 
    }

    static void TestConvertText_EmptyString()
    {
        AssertEqual("", ClipboardFusionHelper.ConvertText(""));
    }

    static void AssertEqual(string? expected, string? actual)
    {
        if (expected != actual)
        {
            throw new Exception($"Test failed! Expected: '{expected}', but got: '{actual}'");
        }
    }
}
