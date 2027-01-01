using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    public class TransparentPanel : Panel
    {
        [Category("Appearance")]
        [DefaultValue(205)]
        public int Opacity { get; set; } = 205;

        [Category("Appearance")]
        public Color GlassColor { get; set; } = Color.FromArgb(248, 250, 252);

        public TransparentPanel()
        {
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            UpdateStyles();
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            int alpha = Opacity < 0 ? 0 : (Opacity > 255 ? 255 : Opacity);
            Color tint = GlassColor == Color.Empty || GlassColor == Color.Transparent
                ? Color.FromArgb(248, 250, 252)
                : GlassColor;

            using (var brush = new SolidBrush(Color.FromArgb(alpha, tint.R, tint.G, tint.B)))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }
}
