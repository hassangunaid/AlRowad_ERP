using System.Drawing;
using System.Windows.Forms;

public class TransparentPanel : Panel
{
    public int Opacity { get; set; } = 100; // درجة الشفافية من 0 (شفاف تماماً) إلى 255 (معتم)

    public TransparentPanel()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.Opaque |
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
        using (var brush = new SolidBrush(Color.FromArgb(Opacity, this.BackColor)))
        {
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }
        base.OnPaint(e);
    }
}
