using System.Numerics;

namespace DirectUI.Core;

public readonly record struct TextHitTestMetrics(
    Vector2 Point,

    Vector2 Size
);

public readonly record struct TextHitTestResult(
    int TextPosition,

    bool IsTrailingHit,

    bool IsInside,

    TextHitTestMetrics Metrics
);