namespace DirectUI;

public class KnobStyle
{
    public BoxStyle BaseStyle { get; set; } = new();

    public Color IndicatorColor { get; set; } = DefaultTheme.Accent;

    public float IndicatorThickness { get; set; } = 2.0f;

    public float StartAngleDegrees { get; set; } = -135f;

    public float AngleRangeDegrees { get; set; } = 270f;
}
