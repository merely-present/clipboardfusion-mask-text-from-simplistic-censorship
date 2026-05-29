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
