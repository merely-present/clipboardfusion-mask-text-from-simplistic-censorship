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

        Console.WriteLine("All tests passed!");
    }

    static void TestConvertText_BasicMapping()
    {
        // ' ' maps to 'ᅟ'
        // '!' maps to 'ǃ'
        // 'A' maps to 'А' (Cyrillic A - if mapping exists)
        AssertEqual("ǃ", ClipboardFusionHelper.ConvertText("!"));
        AssertEqual("ᅟ", ClipboardFusionHelper.ConvertText(" "));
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
