using System.Numerics;

namespace DirectUI.Core;

public interface ITextLayout : IDisposable
{
    Vector2 Size { get; }

    string Text { get; }

    TextHitTestMetrics HitTestTextPosition(int textPosition, bool isTrailingHit);

    TextHitTestResult HitTestPoint(Vector2 point);
}