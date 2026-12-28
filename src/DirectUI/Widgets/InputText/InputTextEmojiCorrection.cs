using DirectUI.Core;
using System.Globalization;
using System.Numerics;
using System.Text;
using Vortice.Mathematics;

namespace DirectUI;

internal static class InputTextEmojiCorrection
{
    internal static string CorrectPuaCharacter(char c)
    {
        if (c >= '\uE000' && c <= '\uF8FF')
        {
            int[] offsetsToTry = {
            0x1000,
            0x1F000 - 0xF000,
            0x10000,
            0x11000,
            0xE000
        };

            foreach (int offset in offsetsToTry)
            {
                int possibleEmojiCode = c + offset;
                if (IsValidEmojiCodePoint(possibleEmojiCode))
                {
                    try
                    {
                        string emoji = char.ConvertFromUtf32(possibleEmojiCode);
                        System.Diagnostics.Debug.WriteLine($"Corrected PUA: U+{(ushort)c:X4} -> U+{possibleEmojiCode:X4} {emoji} (offset: 0x{offset:X4})");
                        return emoji;
                    }
                    catch
                    {
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"No emoji correction found for PUA: U+{(ushort)c:X4}");
        }

        return c switch
        {
            '\uFE0F' => "\uFE0F",
            '\uFE0E' => "\uFE0E",
            _ => c.ToString()
        };
    }

    internal static bool IsValidEmojiCodePoint(int codePoint)
    {
        return (codePoint >= 0x1F000 && codePoint <= 0x1FFFF) ||
               (codePoint >= 0x1F600 && codePoint <= 0x1F64F) ||
               (codePoint >= 0x1F300 && codePoint <= 0x1F5FF) ||
               (codePoint >= 0x1F680 && codePoint <= 0x1F6FF) ||
               (codePoint >= 0x1F900 && codePoint <= 0x1F9FF) ||
               (codePoint >= 0x1FA70 && codePoint <= 0x1FAFF) ||
               (codePoint >= 0x2600 && codePoint <= 0x26FF) ||
               (codePoint >= 0x2700 && codePoint <= 0x27BF) ||
               (codePoint >= 0x2300 && codePoint <= 0x23FF);
    }

    internal static bool IsLikelyCorruptedEmoji(char puaChar, int possibleEmojiCode)
    {
        bool isInCorruptedRange = puaChar >= '\uF300' && puaChar <= '\uF9FF';

        bool isInEmojiRange = (possibleEmojiCode >= 0x1F300 && possibleEmojiCode <= 0x1F5FF) ||
                              (possibleEmojiCode >= 0x1F600 && possibleEmojiCode <= 0x1F64F) ||
                              (possibleEmojiCode >= 0x1F680 && possibleEmojiCode <= 0x1F6FF) ||
                              (possibleEmojiCode >= 0x1F900 && possibleEmojiCode <= 0x1F9FF) ||
                              (possibleEmojiCode >= 0x1FA70 && possibleEmojiCode <= 0x1FAFF);

        return isInCorruptedRange && isInEmojiRange;
    }

    internal static string AttemptAutoCorrection(char c)
    {
        int[] offsetsToTry = { 0x1000, 0x10000, 0xF000 };

        foreach (int offset in offsetsToTry)
        {
            int possibleEmojiCode = c + offset;
            if (possibleEmojiCode >= 0x1F000 && possibleEmojiCode <= 0x1FFFF)
            {
                try
                {
                    string emoji = char.ConvertFromUtf32(possibleEmojiCode);
                    System.Diagnostics.Debug.WriteLine($"Auto-corrected PUA: U+{(ushort)c:X4} -> U+{possibleEmojiCode:X4} {emoji} (offset: 0x{offset:X4})");
                    return emoji;
                }
                catch
                {
                }
            }
        }

        System.Diagnostics.Debug.WriteLine($"No correction found for PUA: U+{(ushort)c:X4}");
        return c.ToString();
    }
}
