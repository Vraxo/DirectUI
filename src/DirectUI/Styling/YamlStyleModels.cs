using Vortice.DirectWrite;

namespace DirectUI.Styling;

internal class YamlAnimationInfo
{
    public float? Duration { get; set; }
    public string? Easing { get; set; }
}

internal class YamlButtonStyle
{
    public float? Roundness { get; set; }
    public object? FillColor { get; set; }
    public object? BorderColor { get; set; }
    public float? BorderLength { get; set; }
    public float? BorderLengthTop { get; set; }
    public float? BorderLengthRight { get; set; }
    public float? BorderLengthBottom { get; set; }
    public float? BorderLengthLeft { get; set; }

    public object? FontColor { get; set; }
    public string? FontName { get; set; }
    public float? FontSize { get; set; }
    public FontWeight? FontWeight { get; set; }
    public FontStyle? FontStyle { get; set; }
    public FontStretch? FontStretch { get; set; }
    public List<float>? Scale { get; set; }

    public YamlAnimationInfo? Animation { get; set; }
}

internal class YamlButtonStylePack
{
    public YamlButtonStyle? Normal { get; set; }
    public YamlButtonStyle? Hover { get; set; }
    public YamlButtonStyle? Pressed { get; set; }
    public YamlButtonStyle? Disabled { get; set; }
    public YamlButtonStyle? Focused { get; set; }
    public YamlButtonStyle? Active { get; set; }
    public YamlButtonStyle? ActiveHover { get; set; }

    public float? Roundness { get; set; }
    public float? BorderLength { get; set; }
    public string? FontName { get; set; }
    public float? FontSize { get; set; }
    public FontWeight? FontWeight { get; set; }
    public FontStyle? FontStyle { get; set; }
    public FontStretch? FontStretch { get; set; }

    public YamlAnimationInfo? Animation { get; set; }
}