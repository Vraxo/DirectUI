using DirectUI.Animation;
using System.Numerics;
using Vortice.DirectWrite;

namespace DirectUI;

public class ButtonStyle : BoxStyle
{
    public Color FontColor { get; set; } = DefaultTheme.Text;

    public string FontName { get; set; } = "Segoe UI Emoji";
    public float FontSize { get; set; } = 14.0f;
    public FontWeight FontWeight { get; set; } = FontWeight.Normal;
    public FontStyle FontStyle { get; set; } = FontStyle.Normal;
    public FontStretch FontStretch { get; set; } = FontStretch.Normal;
    public Vector2 Scale { get; set; } = Vector2.One;

    public AnimationInfo? Animation { get; set; }

    public ButtonStyle() { }

    public ButtonStyle(ButtonStyle other) : base(other)
    {
        this.FontColor = other.FontColor;
        this.FontName = other.FontName;
        this.FontSize = other.FontSize;
        this.FontWeight = other.FontWeight;
        this.FontStyle = other.FontStyle;
        this.FontStretch = other.FontStretch;
        this.Scale = other.Scale;
        this.Animation = other.Animation;
    }
}