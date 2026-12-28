using System;
using System.Drawing;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace loony
{
    public class LoonyButton : Button
    {
        private bool _hover;
        private bool _pressed;

        [Category("Loony")]
        [DefaultValue(6)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius { get; set; } = 6;

        [Category("Loony")]
        [DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool AccentStyle { get; set; } = false;

        public LoonyButton()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = LoonyTheme.Surface;
            ForeColor = LoonyTheme.TextPrimary;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(140, 36);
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
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _pressed = true;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? LoonyTheme.BgDark);

            var rect = new Rectangle(1, 1, Width - 3, Height - 3);
            Color fill, border, textColor;

            if (!Enabled)
            {
                fill = Color.FromArgb(20, 16, 28);
                border = Color.FromArgb(45, 35, 60);
                textColor = Color.FromArgb(95, 75, 120);
            }
            else if (AccentStyle)
            {
                fill = _pressed
                    ? Color.FromArgb(120, 0, 200)
                    : (_hover ? Color.FromArgb(180, 40, 255) : LoonyTheme.Accent);
                border = Color.FromArgb(210, 130, 255);
                textColor = Color.White;
            }
            else
            {
                fill = _pressed
                    ? LoonyTheme.SurfacePressed
                    : (_hover ? LoonyTheme.SurfaceHover : LoonyTheme.Surface);
                border = _hover ? LoonyTheme.Accent : LoonyTheme.BorderSubtle;
                textColor = _hover ? Color.White : LoonyTheme.TextPrimary;
            }

            using (var path = LoonyTheme.RoundedRect(rect, CornerRadius))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, 1.2f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }
    }
}