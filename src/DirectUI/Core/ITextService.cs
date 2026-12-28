using System.Numerics;

namespace DirectUI.Core;

public interface ITextService
{
    Vector2 MeasureText(string text, ButtonStyle style);

    ITextLayout GetTextLayout(string text, ButtonStyle style, Vector2 maxSize, Alignment alignment);

    void Cleanup();
}