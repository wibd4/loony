using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace loony
{
    public class LoonyTabControl : TabControl
    {
        private int _hoveredIndex = -1;

        public LoonyTabControl()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(130, 38);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Padding = new Point(12, 4);
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                return new Rectangle(0, ItemSize.Height + 2, Width, Height - ItemSize.Height - 2);
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is TabPage page)
            {
                page.BackColor = LoonyTheme.BgDark;
                page.ForeColor = LoonyTheme.TextPrimary;
                page.UseVisualStyleBackColor = false;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int found = -1;
            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                {
                    found = i;
                    break;
                }
            }
            if (found != _hoveredIndex)
            {
                _hoveredIndex = found;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.Clear(LoonyTheme.BgDark);

            var headerRect = new Rectangle(0, 0, Width, ItemSize.Height);
            using (var headerBrush = new SolidBrush(LoonyTheme.Surface))
                g.FillRectangle(headerBrush, headerRect);

            using (var lineBrush = new SolidBrush(LoonyTheme.BorderSubtle))
                g.FillRectangle(lineBrush, 0, ItemSize.Height, Width, 2);

            for (int i = 0; i < TabCount; i++)
            {
                var tabRect = GetTabRect(i);
                var drawRect = new Rectangle(tabRect.X, 0, tabRect.Width, ItemSize.Height);
                bool isSelected = (i == SelectedIndex);
                bool isHovered = (i == _hoveredIndex);

                if (isSelected)
                {
                    using var selBrush = new SolidBrush(LoonyTheme.BgDark);
                    g.FillRectangle(selBrush, drawRect);

                    using var accentBrush = new SolidBrush(LoonyTheme.Accent);
                    g.FillRectangle(accentBrush, drawRect.X, ItemSize.Height - 1, drawRect.Width, 3);
                }
                else if (isHovered)
                {
                    using var hoverBrush = new SolidBrush(LoonyTheme.SurfaceHover);
                    g.FillRectangle(hoverBrush, drawRect);
                }

                Color textColor = isSelected
                    ? Color.White
                    : (isHovered ? LoonyTheme.TextPrimary : LoonyTheme.TextMuted);

                TextRenderer.DrawText(
                    g,
                    TabPages[i].Text,
                    Font,
                    drawRect,
                    textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                );
            }
        }
    }
}