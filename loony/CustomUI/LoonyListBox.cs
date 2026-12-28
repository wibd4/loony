using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace loony
{
    public class LoonyListBox : ListBox
    {
        private int _hoveredIndex = -1;

        [Category("Loony")]
        [DefaultValue(32)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int RowHeight
        {
            get => ItemHeight;
            set
            {
                ItemHeight = Math.Max(18, value);
                Invalidate();
            }
        }

        [Category("Loony")]
        [DefaultValue(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowAccentBar { get; set; } = true;

        public LoonyListBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            BorderStyle = BorderStyle.None;
            IntegralHeight = false;
            ItemHeight = 32;

            BackColor = LoonyTheme.Surface;
            ForeColor = LoonyTheme.TextPrimary;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Cursor = Cursors.Hand;

            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int index = IndexFromPoint(e.Location);
            if (index != _hoveredIndex)
            {
                if (_hoveredIndex >= 0 && _hoveredIndex < Items.Count)
                    Invalidate(GetItemRectangle(_hoveredIndex));

                _hoveredIndex = index;

                if (_hoveredIndex >= 0 && _hoveredIndex < Items.Count)
                    Invalidate(GetItemRectangle(_hoveredIndex));
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                int prev = _hoveredIndex;
                _hoveredIndex = -1;
                if (prev >= 0 && prev < Items.Count)
                    Invalidate(GetItemRectangle(prev));
            }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                using var emptyBrush = new SolidBrush(LoonyTheme.Surface);
                e.Graphics.FillRectangle(emptyBrush, e.Bounds);
                return;
            }

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool isHovered = (e.Index == _hoveredIndex);

            Color rowBack = isSelected
                ? LoonyTheme.SurfacePressed
                : (isHovered ? LoonyTheme.SurfaceHover : LoonyTheme.Surface);

            Color textColor = isSelected
                ? Color.White
                : (isHovered ? LoonyTheme.TextPrimary : LoonyTheme.TextMuted);

            using (var bgBrush = new SolidBrush(rowBack))
                g.FillRectangle(bgBrush, e.Bounds);

            // Неоновая полоска слева у выбранного элемента
            if (isSelected && ShowAccentBar)
            {
                var barRect = new Rectangle(e.Bounds.X, e.Bounds.Y + 4, 3, e.Bounds.Height - 8);
                using var accentBrush = new SolidBrush(LoonyTheme.Accent);
                g.FillRectangle(accentBrush, barRect);
            }

            using (var sepPen = new Pen(Color.FromArgb(30, 20, 46), 1f))
                g.DrawLine(sepPen, e.Bounds.X + 8, e.Bounds.Bottom - 1, e.Bounds.Right - 8, e.Bounds.Bottom - 1);

            string text = GetItemText(Items[e.Index]);
            var textRect = new Rectangle(
                e.Bounds.X + (ShowAccentBar ? 12 : 10),
                e.Bounds.Y,
                e.Bounds.Width - 20,
                e.Bounds.Height
            );

            TextRenderer.DrawText(
                g,
                text,
                isSelected ? new Font(Font, FontStyle.Bold) : Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
            );
        }
    }
}