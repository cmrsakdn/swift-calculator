using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HesapMakinesi.Controls;

public class RoundedButton : Button
{
    private bool _isHovered;
    private bool _isPressed;
    private bool _isFlashing;
    private bool _isActive;
    private int _cornerRadius = 16;
    private Color _normalBackColor = Color.FromArgb(32, 36, 48);
    private Color _hoverBackColor = Color.FromArgb(42, 48, 64);
    private Color _pressedBackColor = Color.FromArgb(24, 27, 36);
    private Color _borderColor = Color.FromArgb(43, 49, 66);
    private Color _activeBackColor = Color.FromArgb(79, 70, 229);
    private Color _activeBorderColor = Color.FromArgb(129, 140, 248);
    private Color _activeForeColor = Color.White;
    private System.Windows.Forms.Timer? _flashTimer;

    public RoundedButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        TabStop = false;
        BackColor = _normalBackColor;
        ForeColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI Semibold", 15f, FontStyle.Regular, GraphicsUnit.Point);
    }

    protected override bool ShowFocusCues => false;

    [Category("Appearance")]
    [DefaultValue(16)]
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
    public Color NormalBackColor
    {
        get => _normalBackColor;
        set
        {
            _normalBackColor = value;
            BackColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color HoverBackColor
    {
        get => _hoverBackColor;
        set
        {
            _hoverBackColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color PressedBackColor
    {
        get => _pressedBackColor;
        set
        {
            _pressedBackColor = value;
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
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ActiveBackColor
    {
        get => _activeBackColor;
        set
        {
            _activeBackColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ActiveBorderColor
    {
        get => _activeBorderColor;
        set
        {
            _activeBorderColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color ActiveForeColor
    {
        get => _activeForeColor;
        set
        {
            _activeForeColor = value;
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value)
            {
                return;
            }

            _isActive = value;
            Invalidate();
        }
    }

    public void Flash()
    {
        _isFlashing = true;
        Invalidate();

        _flashTimer ??= CreateFlashTimer();
        _flashTimer.Stop();
        _flashTimer.Start();
    }

    private System.Windows.Forms.Timer CreateFlashTimer()
    {
        var timer = new System.Windows.Forms.Timer { Interval = 95 };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            _isFlashing = false;
            Invalidate();
        };
        return timer;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        if (mevent.Button == MouseButtons.Left)
        {
            _isPressed = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        _isPressed = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color parentColor = Parent?.BackColor ?? Color.FromArgb(17, 19, 24);
        using (var bgBrush = new SolidBrush(parentColor))
        {
            g.FillRectangle(bgBrush, ClientRectangle);
        }

        Color fillColor;
        Color borderColor;
        Color textColor;

        if (_isPressed || _isFlashing)
        {
            fillColor = _isActive ? ControlPaint.Dark(_activeBackColor, 0.08f) : _pressedBackColor;
            borderColor = _isActive ? _activeBorderColor : _borderColor;
            textColor = _isActive ? _activeForeColor : ForeColor;
        }
        else if (_isActive)
        {
            fillColor = _isHovered ? ControlPaint.Light(_activeBackColor, 0.08f) : _activeBackColor;
            borderColor = _activeBorderColor;
            textColor = _activeForeColor;
        }
        else if (_isHovered)
        {
            fillColor = _hoverBackColor;
            borderColor = _borderColor;
            textColor = ForeColor;
        }
        else
        {
            fillColor = _normalBackColor;
            borderColor = _borderColor;
            textColor = ForeColor;
        }

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        using GraphicsPath path = CreateRoundedRectPath(bounds, _cornerRadius);
        using (var fillBrush = new SolidBrush(fillColor))
        {
            g.FillPath(fillBrush, path);
        }

        using (var borderPen = new Pen(borderColor, 1f))
        {
            g.DrawPath(borderPen, path);
        }

        Rectangle textBounds = ClientRectangle;
        if (_isPressed || _isFlashing)
        {
            textBounds.Offset(0, 1);
        }

        TextRenderer.DrawText(
            g,
            Text,
            Font,
            textBounds,
            textColor,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _flashTimer?.Stop();
            _flashTimer?.Dispose();
            _flashTimer = null;
        }

        base.Dispose(disposing);
    }

    internal static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        float effectiveRadius = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f);
        if (effectiveRadius <= 0.1f)
        {
            path.AddRectangle(bounds);
            return path;
        }

        float diameter = effectiveRadius * 2f;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180f, 90f);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270f, 90f);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0f, 90f);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90f, 90f);
        path.CloseFigure();
        return path;
    }
}
