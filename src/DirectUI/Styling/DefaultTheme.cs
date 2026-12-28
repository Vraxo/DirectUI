using DirectUI.Drawing;

namespace DirectUI;

public static class DefaultTheme
{

    private static class DAWThemeColors
    {
        public static readonly Color Control = new Color(75, 75, 75, 255);
        public static readonly Color ControlHover = new Color(90, 90, 90, 255);
        public static readonly Color Border = new Color(30, 30, 30, 255);

        public static readonly Color Accent = new Color(0, 190, 190, 255);
        public static readonly Color AccentBorder = new Color(128, 222, 222, 255);

        public static readonly Color DisabledFill = new Color(55, 55, 55, 255);
        public static readonly Color DisabledBorder = new Color(40, 40, 40, 255);
        public static readonly Color DisabledText = new Color(128, 128, 128, 255);

        public static readonly Color Text = new Color(221, 221, 221, 255);
    }

    private static class Ue5ThemeColors
    {
        public static readonly Color Fill = new Color(42, 42, 42, 255);
        public static readonly Color FillLighter = new Color(58, 58, 58, 255);
        public static readonly Color Border = new Color(21, 21, 21, 255);

        public static readonly Color Hover = new Color(160, 160, 160, 255);

        public static readonly Color Accent = new Color(255, 171, 0, 255);
        public static readonly Color AccentBorder = new Color(255, 187, 51, 255);

        public static readonly Color DisabledFill = new Color(32, 32, 32, (byte)(255 * 0.8f));
        public static readonly Color DisabledBorder = new Color(48, 48, 48, (byte)(255 * 0.8f));
        public static readonly Color DisabledText = new Color(128, 128, 128, 255);

        public static readonly Color Text = new Color(240, 240, 240, 255);
    }

    private static class OriginalColors
    {
        public static readonly Color NormalFill = new Color(64, 64, 77, 255);
        public static readonly Color NormalBorder = new Color(102, 102, 115, 255);
        public static readonly Color HoverFill = new Color(89, 89, 102, 255);
        public static readonly Color HoverBorder = new Color(128, 128, 140, 255);
        public static readonly Color Accent = new Color(51, 102, 204, 255);
        public static readonly Color AccentBorder = new Color(77, 128, 230, 255);
        public static readonly Color DisabledFill = new Color(51, 51, 51, (byte)(255 * 0.8f));
        public static readonly Color DisabledBorder = new Color(77, 77, 77, (byte)(255 * 0.8f));
        public static readonly Color DisabledText = new Color(128, 128, 128, 255);
        public static readonly Color Text = Colors.WhiteSmoke;
    }

    private static class UnityEditorThemeColors
    {
        public static readonly Color Fill = new Color(56, 56, 56, 255);
        public static readonly Color Border = new Color(35, 35, 35, 255);
        public static readonly Color SelectionBlue = new Color(62, 95, 150, 255);
        public static readonly Color SelectionBlueBorder = new Color(75, 116, 185, 255);

        public static readonly Color DisabledFill = new Color(56, 56, 56, (byte)(255 * 0.8f));
        public static readonly Color DisabledBorder = new Color(32, 32, 32, (byte)(255 * 0.8f));
        public static readonly Color DisabledText = new Color(128, 128, 128, 255);

        public static readonly Color Text = new Color(207, 207, 207, 255);
    }



    public static readonly Color White = Colors.White;
    public static readonly Color Black = Colors.Black;
    public static readonly Color Transparent = Colors.Transparent;

     

     

    public static readonly Color NormalFill = OriginalColors.NormalFill;
    public static readonly Color NormalBorder = OriginalColors.NormalBorder;
    public static readonly Color HoverFill = OriginalColors.HoverFill;
    public static readonly Color HoverBorder = OriginalColors.HoverBorder;
    public static readonly Color Accent = OriginalColors.Accent;
    public static readonly Color AccentBorder = OriginalColors.AccentBorder;
    public static readonly Color DisabledFill = OriginalColors.DisabledFill;
    public static readonly Color DisabledBorder = OriginalColors.DisabledBorder;
    public static readonly Color DisabledText = OriginalColors.DisabledText;
    public static readonly Color FocusBorder = new Color(135, 206, 250, 255);
    public static readonly Color Text = OriginalColors.Text;
}