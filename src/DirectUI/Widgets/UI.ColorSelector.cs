using DirectUI.Drawing;
using System.Numerics;

namespace DirectUI;

public static partial class UI
{
    public static bool ColorSelector(
        string id,
        string selectedColorHex,
        IReadOnlyList<string> availableColors,
        Vector2 swatchSize,
        out string? newSelectedColor,
        float gap = 10f)
    {
        if (!IsContextValid() || availableColors is null || availableColors.Count == 0)
        {
            newSelectedColor = null;
            return false;
        }

        newSelectedColor = null;
        bool selectionChanged = false;

        var swatchTheme = new ButtonStylePack
        {
            Roundness = 0.5f,
            BorderLength = 3f,
        };
        swatchTheme.Active.BorderColor = Colors.White;
        swatchTheme.ActiveHover.BorderColor = Colors.White;

        swatchTheme.Normal.BorderColor = Colors.Transparent;
        swatchTheme.Hover.BorderColor = Colors.Transparent;

        BeginHBoxContainer(id + "_hbox", Context.Layout.GetCurrentPosition(), gap);

        foreach (var colorHex in availableColors)
        {
            bool isSelected = colorHex == selectedColorHex;

            var fillColor = ParseColorHex(colorHex);
            swatchTheme.Normal.FillColor = fillColor;
            swatchTheme.Hover.FillColor = fillColor;
            swatchTheme.Active.FillColor = fillColor;
            swatchTheme.ActiveHover.FillColor = fillColor;

            if (Button(id + "_swatch_" + colorHex, "", size: swatchSize, theme: swatchTheme, isActive: isSelected))
            {
                if (!isSelected)
                {
                    newSelectedColor = colorHex;
                    selectionChanged = true;
                }
            }
        }

        EndHBoxContainer();

        return selectionChanged;
    }

    private static Color ParseColorHex(string hex)
    {
        if (!string.IsNullOrEmpty(hex) && hex.StartsWith("#") && hex.Length == 7)
        {
            try
            {
                byte r = Convert.ToByte(hex.Substring(1, 2), 16);
                byte g = Convert.ToByte(hex.Substring(3, 2), 16);
                byte b = Convert.ToByte(hex.Substring(5, 2), 16);
                return new Color(r, g, b, 255);
            }
            catch
            {
                return DefaultTheme.Accent;
            }
        }
        return DefaultTheme.Accent;
    }
}