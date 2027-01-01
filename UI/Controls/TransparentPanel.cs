using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    public class TransparentPanel : Panel
    {
        private int _opacity = 135;
        private Color _glassColor = Color.FromArgb(248, 250, 252);
        private Control _subscribedParent;

        private Bitmap _cachedGlassBitmap;
        private Size _cachedSize;
        private Point _cachedLocation;
        private Size _cachedParentSize;
        private Image _cachedParentImage;
        private int _cachedOpacity;
        private Color _cachedColor;

        [Category("Appearance")]
        [DefaultValue(135)]
        public int Opacity
        {
            get => _opacity;
            set
            {
                if (_opacity == value) return;
                _opacity = value;
                InvalidateGlassCache();
                Invalidate(true);
            }
        }

        [Category("Appearance")]
        public Color GlassColor
        {
            get => _glassColor;
            set
            {
                if (_glassColor == value) return;
                _glassColor = value;
                InvalidateGlassCache();
                Invalidate(true);
            }
        }

        public TransparentPanel()
        {
            SetStyle(
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);
            UpdateStyles();
            this.BackColor = Color.Transparent;
        }

        private void InvalidateGlassCache()
        {
            if (_cachedGlassBitmap != null)
            {
                _cachedGlassBitmap.Dispose();
                _cachedGlassBitmap = null;
            }
        }

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);
            InvalidateGlassCache();
            this.Invalidate(true);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            InvalidateGlassCache();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (_subscribedParent != null)
            {
                _subscribedParent.Resize -= Parent_Invalidated;
                _subscribedParent.BackgroundImageChanged -= Parent_Invalidated;
                _subscribedParent = null;
            }

            if (this.Parent != null)
            {
                _subscribedParent = this.Parent;
                _subscribedParent.Resize += Parent_Invalidated;
                _subscribedParent.BackgroundImageChanged += Parent_Invalidated;
            }

            InvalidateGlassCache();
            this.Invalidate(true);
        }

        private void Parent_Invalidated(object sender, EventArgs e)
        {
            InvalidateGlassCache();
            if (!this.IsDisposed)
                this.Invalidate(true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (this.Parent != null &&
                this.Parent.BackgroundImage != null &&
                this.Parent.ClientSize.Width > 0 &&
                this.Parent.ClientSize.Height > 0 &&
                this.ClientSize.Width > 0 &&
                this.ClientSize.Height > 0)
            {
                EnsureGlassCache();
                if (_cachedGlassBitmap != null)
                {
                    e.Graphics.DrawImageUnscaled(_cachedGlassBitmap, 0, 0);
                    return;
                }
            }

            base.OnPaintBackground(e);

            int alpha = _opacity < 0 ? 0 : (_opacity > 255 ? 255 : _opacity);
            Color tint = _glassColor == Color.Empty || _glassColor == Color.Transparent
                ? Color.FromArgb(248, 250, 252)
                : _glassColor;

            using (var brush = new SolidBrush(Color.FromArgb(alpha, tint.R, tint.G, tint.B)))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void EnsureGlassCache()
        {
            var parentImg = this.Parent.BackgroundImage;
            var parentSize = this.Parent.ClientSize;
            var mySize = this.ClientSize;
            var myLoc = this.Location;

            if (_cachedGlassBitmap != null &&
                _cachedSize == mySize &&
                _cachedLocation == myLoc &&
                _cachedParentSize == parentSize &&
                ReferenceEquals(_cachedParentImage, parentImg) &&
                _cachedOpacity == _opacity &&
                _cachedColor == _glassColor)
            {
                return;
            }

            InvalidateGlassCache();

            var bmp = new Bitmap(mySize.Width, mySize.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.Bilinear;
                g.CompositingQuality = CompositingQuality.HighSpeed;
                var destRect = new Rectangle(-myLoc.X, -myLoc.Y, parentSize.Width, parentSize.Height);
                g.DrawImage(parentImg, destRect);

                int alpha = _opacity < 0 ? 0 : (_opacity > 255 ? 255 : _opacity);
                Color tint = _glassColor == Color.Empty || _glassColor == Color.Transparent
                    ? Color.FromArgb(248, 250, 252)
                    : _glassColor;

                using (var brush = new SolidBrush(Color.FromArgb(alpha, tint.R, tint.G, tint.B)))
                {
                    g.FillRectangle(brush, 0, 0, mySize.Width, mySize.Height);
                }
            }

            _cachedGlassBitmap = bmp;
            _cachedSize = mySize;
            _cachedLocation = myLoc;
            _cachedParentSize = parentSize;
            _cachedParentImage = parentImg;
            _cachedOpacity = _opacity;
            _cachedColor = _glassColor;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_subscribedParent != null)
                {
                    _subscribedParent.Resize -= Parent_Invalidated;
                    _subscribedParent.BackgroundImageChanged -= Parent_Invalidated;
                    _subscribedParent = null;
                }
                InvalidateGlassCache();
            }
            base.Dispose(disposing);
        }
    }
}
