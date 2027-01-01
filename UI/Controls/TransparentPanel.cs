using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    public class TransparentPanel : Panel
    {
        [Category("Appearance")]
        [DefaultValue(135)]
        public int Opacity { get; set; } = 135;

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

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);
            this.Invalidate();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (this.Parent != null)
            {
                this.Parent.Resize -= Parent_Invalidated;
                this.Parent.Resize += Parent_Invalidated;
                this.Parent.BackgroundImageChanged -= Parent_Invalidated;
                this.Parent.BackgroundImageChanged += Parent_Invalidated;
            }
            this.Invalidate();
        }

        private void Parent_Invalidated(object sender, EventArgs e)
        {
            if (!this.IsDisposed)
                this.Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (this.Parent != null &&
                this.Parent.BackgroundImage != null &&
                this.Parent.ClientSize.Width > 0 &&
                this.Parent.ClientSize.Height > 0)
            {
                var state = e.Graphics.Save();
                try
                {
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    var destRect = new Rectangle(-this.Left, -this.Top, this.Parent.ClientSize.Width, this.Parent.ClientSize.Height);
                    e.Graphics.DrawImage(this.Parent.BackgroundImage, destRect);
                }
                finally
                {
                    e.Graphics.Restore(state);
                }
            }
            else
            {
                base.OnPaintBackground(e);
            }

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
