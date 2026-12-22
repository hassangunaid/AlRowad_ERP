using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GlassPanel : Panel
{
    private int _opacity = 120;
    private int _borderRadius = 15;
    private Color _glassColor = Color.Black;
    private Color _borderColor = Color.FromArgb(80, 255, 255, 255);
    private int _borderThickness = 1;

    [Category("Glass Appearance")]
    [Description("درجة الشفافية من 0 (شفاف تماماً) إلى 255 (معتم)")]
    public int Opacity
    {
        get => _opacity;
        set { _opacity = Math.Max(0, Math.Min(255, value)); Invalidate(); }
    }

    [Category("Glass Appearance")]
    [Description("درجة انحناء الحواف الدائرية")]
    public int BorderRadius
    {
        get => _borderRadius;
        set { _borderRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Glass Appearance")]
    [Description("لون المربع الشفاف")]
    public Color GlassColor
    {
        get => _glassColor;
        set { _glassColor = value; Invalidate(); }
    }

    [Category("Glass Appearance")]
    [Description("لون الإطار الخارجي")]
    public Color BorderColor
    {
        get => _borderColor;
        set { _borderColor = value; Invalidate(); }
    }

    [Category("Glass Appearance")]
    [Description("سُمك الإطار الخارجي")]
    public int BorderThickness
    {
        get => _borderThickness;
        set { _borderThickness = Math.Max(0, value); Invalidate(); }
    }

    public GlassPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.ResizeRedraw, true);
        this.BackColor = Color.Transparent;
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= 0x20; // WS_EX_TRANSPARENT
            return cp;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

        using (GraphicsPath path = GetRoundedPath(rect, _borderRadius))
        {
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(_opacity, _glassColor)))
            {
                e.Graphics.FillPath(brush, path);
            }

            if (_borderThickness > 0)
            {
                using (Pen pen = new Pen(_borderColor, _borderThickness))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }

    private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(rect);
            return path;
        }
        int diameter = radius * 2;
        Size size = new Size(diameter, diameter);
        Rectangle arc = new Rectangle(rect.Location, size);

        path.AddArc(arc, 180, 90);
        arc.X = rect.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }
}
