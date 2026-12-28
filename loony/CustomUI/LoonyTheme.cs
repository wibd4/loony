using System.Drawing;
using System.Drawing.Drawing2D;

namespace loony
{
    public static class LoonyTheme
    {
        public static readonly Color BgDark = Color.FromArgb(11, 8, 18);
        public static readonly Color Surface = Color.FromArgb(18, 12, 28);
        public static readonly Color SurfaceHover = Color.FromArgb(45, 25, 75);
        public static readonly Color SurfacePressed = Color.FromArgb(65, 30, 110);
        public static readonly Color Accent = Color.FromArgb(157, 0, 255);
        public static readonly Color BorderSubtle = Color.FromArgb(60, 35, 95);
        public static readonly Color TextPrimary = Color.FromArgb(215, 160, 255);
        public static readonly Color TextMuted = Color.FromArgb(150, 110, 190);
        public static readonly Color Danger = Color.FromArgb(180, 20, 70);

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}