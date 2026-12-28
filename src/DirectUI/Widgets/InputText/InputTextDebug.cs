using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextDebug
{
    internal static void DebugStringInfo(string text)
    {
        StringInfo si = new StringInfo(text);
        StringBuilder debug = new StringBuilder();
        debug.AppendLine($"=== STRING DEBUG ===");
        debug.AppendLine($"Text: '{text}'");
        debug.AppendLine($"Length (chars): {text.Length}");
        debug.AppendLine($"Graphemes: {si.LengthInTextElements}");
        debug.AppendLine($"Codepoints: {text.EnumerateRunes().Count()}");

        for (int i = 0; i < si.LengthInTextElements; i++)
        {
            string grapheme = si.SubstringByTextElements(i, 1);
            debug.AppendLine($"  Grapheme {i}: '{grapheme}' (Char length: {grapheme.Length})");

            var runes = grapheme.EnumerateRunes();
            int runeIndex = 0;
            foreach (Rune rune in runes)
            {
                debug.AppendLine($"    Rune {runeIndex}: U+{rune.Value:X4} '{rune}'");
                runeIndex++;
            }
        }

        byte[] utf8Bytes = Encoding.UTF8.GetBytes(text);
        debug.AppendLine($"UTF-8 Bytes: {BitConverter.ToString(utf8Bytes)}");

        System.Diagnostics.Debug.WriteLine(debug.ToString());
    }

    internal static void DebugTypedCharacters(IEnumerable<char> typedChars)
    {
        var chars = typedChars.ToArray();
        StringBuilder debug = new StringBuilder();
        debug.AppendLine($"=== TYPED CHARACTERS DEBUG ===");
        debug.AppendLine($"Count: {chars.Length}");

        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];
            debug.AppendLine($"  Char {i}: '{c}' (U+{(ushort)c:X4}) - High surrogate: {char.IsHighSurrogate(c)}, Low surrogate: {char.IsLowSurrogate(c)}");
        }

        string asString = new string(chars);
        debug.AppendLine($"As string: '{asString}'");

        StringInfo si = new StringInfo(asString);
        debug.AppendLine($"Graphemes in typed: {si.LengthInTextElements}");

        System.Diagnostics.Debug.WriteLine(debug.ToString());
    }

    internal static void DebugSurrogateHandling(IEnumerable<char> typedChars)
    {
        var chars = typedChars.ToArray();
        StringBuilder debug = new StringBuilder();
        debug.AppendLine($"=== SURROGATE PAIR DEBUG ===");

        for (int i = 0; i < chars.Length; i++)
        {
            char c = chars[i];
            bool isHigh = char.IsHighSurrogate(c);
            bool isLow = char.IsLowSurrogate(c);

            debug.AppendLine($"Char {i}: '{c}' (U+{(ushort)c:X4}) - High: {isHigh}, Low: {isLow}");

            if (isHigh && i + 1 < chars.Length && char.IsLowSurrogate(chars[i + 1]))
            {
                int codePoint = char.ConvertToUtf32(c, chars[i + 1]);
                debug.AppendLine($"  >>> SURROGATE PAIR: U+{codePoint:X4} '{char.ConvertFromUtf32(codePoint)}'");
                i++;
            }
            else if (isHigh || isLow)
            {
                debug.AppendLine($"  >>> INCOMPLETE SURROGATE PAIR!");
            }
        }

        System.Diagnostics.Debug.WriteLine(debug.ToString());
    }
}
