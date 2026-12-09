using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HesapMakinesi.Controls;

public class RoundedPanel : Panel
{
    private int _cornerRadius = 18;
    private Color _fillColor = Color.FromArgb(26, 29, 38);
    private Color _borderColor = Color.FromArgb(40, 45, 60);
    private float _borderThickness = 1f;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        BackColor = _fillColor;
    }

    [Category("Appearance")]
    [DefaultValue(18)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(0, value);
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            BackColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DefaultValue(1f)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Max(0f, value);
            Invalidate();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color parentColor = Parent?.BackColor ?? Color.FromArgb(17, 19, 24);
        using (var bgBrush = new SolidBrush(parentColor))
        {
            g.FillRectangle(bgBrush, ClientRectangle);
        }

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        using GraphicsPath path = RoundedButton.CreateRoundedRectPath(bounds, _cornerRadius);
        using (var fillBrush = new SolidBrush(_fillColor))
        {
            g.FillPath(fillBrush, path);
        }

        if (_borderThickness > 0f)
        {
            using var borderPen = new Pen(_borderColor, _borderThickness);
            g.DrawPath(borderPen, path);
        }
    }
}
