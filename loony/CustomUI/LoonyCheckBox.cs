using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace loony
{
    public class LoonyCheckBox : CheckBox
    {
        private const int BoxSize = 18;
        private const int TextSpacing = 8;
        private bool _hover;

        public LoonyCheckBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            AutoSize = true;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            ForeColor = LoonyTheme.TextPrimary;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var textSize = TextRenderer.MeasureText(
                Text,
                Font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.SingleLine
            );

            int width = 1 + BoxSize + TextSpacing + textSize.Width + 6;
            int height = Math.Max(BoxSize + 6, textSize.Height + 6);
            return new Size(width, height);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (AutoSize)
                Size = GetPreferredSize(Size.Empty);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (AutoSize)
                Size = GetPreferredSize(Size.Empty);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? LoonyTheme.BgDark);

            int boxY = (Height - BoxSize) / 2;
            var boxRect = new Rectangle(1, boxY, BoxSize, BoxSize);

            Color fill = Checked
                ? LoonyTheme.Accent
                : (_hover ? LoonyTheme.SurfaceHover : LoonyTheme.Surface);
            Color border = Checked || _hover
                ? LoonyTheme.Accent
                : LoonyTheme.BorderSubtle;

            using (var path = LoonyTheme.RoundedRect(boxRect, 4))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, 1.3f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            if (Checked)
            {
                using var checkPen = new Pen(Color.White, 2.2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(checkPen, new[]
                {
                    new Point(boxRect.X + 4, boxRect.Y + 9),
                    new Point(boxRect.X + 8, boxRect.Y + 13),
                    new Point(boxRect.X + 14, boxRect.Y + 5)
                });
            }

            var textRect = new Rectangle(
                boxRect.Right + TextSpacing,
                0,
                Width - boxRect.Right - TextSpacing,
                Height
            );

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                textRect,
                Enabled ? (_hover ? Color.White : ForeColor) : Color.FromArgb(95, 75, 120),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            );
        }
    }
}