using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using HesapMakinesi.Controls;

namespace HesapMakinesi;

public partial class CalculatorForm : Form
{
    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaUseImmersiveDarkModeBefore20H1 = 19;

    private static readonly Color NormalDisplayColor = Color.FromArgb(248, 250, 252);
    private static readonly Color ErrorDisplayColor = Color.FromArgb(248, 113, 113);

    private readonly CalculatorEngine _engine = new();
    private readonly Font[] _displayFonts;
    private readonly Dictionary<char, RoundedButton> _digitButtons;
    private readonly Dictionary<CalculatorOperator, RoundedButton> _operatorButtons;
    private Icon? _generatedIcon;

    public CalculatorForm()
    {
        InitializeComponent();

        _displayFonts = new[]
        {
            new Font("Segoe UI Semibold", 34F, FontStyle.Regular, GraphicsUnit.Point),
            new Font("Segoe UI Semibold", 28F, FontStyle.Regular, GraphicsUnit.Point),
            new Font("Segoe UI Semibold", 23F, FontStyle.Regular, GraphicsUnit.Point),
            new Font("Segoe UI Semibold", 19F, FontStyle.Regular, GraphicsUnit.Point),
            new Font("Segoe UI Semibold", 15.5F, FontStyle.Regular, GraphicsUnit.Point)
        };

        _digitButtons = new Dictionary<char, RoundedButton>
        {
            ['0'] = btn0,
            ['1'] = btn1,
            ['2'] = btn2,
            ['3'] = btn3,
            ['4'] = btn4,
            ['5'] = btn5,
            ['6'] = btn6,
            ['7'] = btn7,
            ['8'] = btn8,
            ['9'] = btn9
        };

        _operatorButtons = new Dictionary<CalculatorOperator, RoundedButton>
        {
            [CalculatorOperator.Add] = btnAdd,
            [CalculatorOperator.Subtract] = btnSubtract,
            [CalculatorOperator.Multiply] = btnMultiply,
            [CalculatorOperator.Divide] = btnDivide
        };

        ApplyTheme();
        WireEvents();
        ApplyGeneratedIcon();
        Disposed += (_, _) => DisposeCachedResources();
        UpdateDisplay();
    }

    private void ApplyTheme()
    {
        RoundedButton[] digitLikeButtons =
        {
            btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9, btnToggleSign, btnDecimal
        };

        foreach (RoundedButton button in digitLikeButtons)
        {
            button.NormalBackColor = Color.FromArgb(32, 36, 48);
            button.HoverBackColor = Color.FromArgb(44, 50, 66);
            button.PressedBackColor = Color.FromArgb(24, 27, 36);
            button.BorderColor = Color.FromArgb(45, 51, 68);
            button.ForeColor = Color.FromArgb(248, 250, 252);
            button.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Point);
        }

        RoundedButton[] utilityButtons = { btnBackspace, btnPercent };
        foreach (RoundedButton button in utilityButtons)
        {
            button.NormalBackColor = Color.FromArgb(40, 46, 62);
            button.HoverBackColor = Color.FromArgb(52, 60, 80);
            button.PressedBackColor = Color.FromArgb(31, 36, 49);
            button.BorderColor = Color.FromArgb(56, 64, 86);
            button.ForeColor = Color.FromArgb(203, 213, 225);
            button.Font = new Font(
                button == btnBackspace ? "Segoe UI Symbol" : "Segoe UI Semibold",
                15F,
                FontStyle.Regular,
                GraphicsUnit.Point);
        }

        btnClear.NormalBackColor = Color.FromArgb(58, 34, 41);
        btnClear.HoverBackColor = Color.FromArgb(75, 42, 51);
        btnClear.PressedBackColor = Color.FromArgb(46, 27, 33);
        btnClear.BorderColor = Color.FromArgb(88, 48, 59);
        btnClear.ForeColor = Color.FromArgb(252, 165, 165);
        btnClear.Font = new Font("Segoe UI Semibold", 15.5F, FontStyle.Regular, GraphicsUnit.Point);

        foreach (RoundedButton button in _operatorButtons.Values)
        {
            button.NormalBackColor = Color.FromArgb(38, 43, 71);
            button.HoverBackColor = Color.FromArgb(50, 57, 94);
            button.PressedBackColor = Color.FromArgb(30, 34, 58);
            button.BorderColor = Color.FromArgb(60, 68, 112);
            button.ForeColor = Color.FromArgb(165, 180, 252);
            button.ActiveBackColor = Color.FromArgb(79, 70, 229);
            button.ActiveBorderColor = Color.FromArgb(129, 140, 248);
            button.ActiveForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        }

        btnEquals.NormalBackColor = Color.FromArgb(99, 102, 241);
        btnEquals.HoverBackColor = Color.FromArgb(117, 120, 245);
        btnEquals.PressedBackColor = Color.FromArgb(79, 70, 229);
        btnEquals.BorderColor = Color.FromArgb(129, 140, 248);
        btnEquals.ForeColor = Color.White;
        btnEquals.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Regular, GraphicsUnit.Point);

        toolTip.SetToolTip(lblDisplay, "Sonucu kopyalamak için tıklayın veya Ctrl+C kullanın");
        toolTip.SetToolTip(btnClear, "Tümünü temizle (Esc)");
        toolTip.SetToolTip(btnBackspace, "Son rakamı sil (Backspace)");
        toolTip.SetToolTip(btnPercent, "Yüzde (%)");
        toolTip.SetToolTip(btnToggleSign, "İşareti değiştir");
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        TryEnableDarkTitleBar();
    }

    private void WireEvents()
    {
        foreach (KeyValuePair<char, RoundedButton> pair in _digitButtons)
        {
            char digit = pair.Key;
            pair.Value.Click += (_, _) =>
            {
                _engine.InputDigit(digit);
                UpdateDisplay();
            };
        }

        foreach (KeyValuePair<CalculatorOperator, RoundedButton> pair in _operatorButtons)
        {
            CalculatorOperator op = pair.Key;
            pair.Value.Click += (_, _) =>
            {
                _engine.InputOperator(op);
                UpdateDisplay();
            };
        }

        btnDecimal.Click += (_, _) =>
        {
            _engine.InputDecimalSeparator();
            UpdateDisplay();
        };

        btnEquals.Click += (_, _) =>
        {
            _engine.Evaluate();
            UpdateDisplay();
        };

        btnPercent.Click += (_, _) =>
        {
            _engine.ApplyPercent();
            UpdateDisplay();
        };

        btnToggleSign.Click += (_, _) =>
        {
            _engine.ToggleSign();
            UpdateDisplay();
        };

        btnBackspace.Click += (_, _) =>
        {
            _engine.Backspace();
            UpdateDisplay();
        };

        btnClear.Click += (_, _) =>
        {
            _engine.ClearAll();
            UpdateDisplay();
        };

        lblDisplay.Cursor = Cursors.Hand;
        lblDisplay.Click += (_, _) => CopyResultToClipboard();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Enter:
                btnEquals.Flash();
                _engine.Evaluate();
                UpdateDisplay();
                return true;

            case Keys.Escape:
                btnClear.Flash();
                _engine.ClearAll();
                UpdateDisplay();
                return true;

            case Keys.Back:
                btnBackspace.Flash();
                _engine.Backspace();
                UpdateDisplay();
                return true;

            case Keys.Delete:
                btnClear.Flash();
                _engine.ClearEntry();
                UpdateDisplay();
                return true;

            case Keys.Control | Keys.C:
                CopyResultToClipboard();
                return true;

            case Keys.Control | Keys.V:
                PasteFromClipboard();
                return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);

        char ch = e.KeyChar;
        if (ch >= '0' && ch <= '9')
        {
            _digitButtons[ch].Flash();
            _engine.InputDigit(ch);
            UpdateDisplay();
            e.Handled = true;
            return;
        }

        switch (ch)
        {
            case '+':
                TriggerOperator(CalculatorOperator.Add);
                e.Handled = true;
                break;

            case '-':
                TriggerOperator(CalculatorOperator.Subtract);
                e.Handled = true;
                break;

            case '*':
            case 'x':
            case 'X':
                TriggerOperator(CalculatorOperator.Multiply);
                e.Handled = true;
                break;

            case '/':
                TriggerOperator(CalculatorOperator.Divide);
                e.Handled = true;
                break;

            case '.':
            case ',':
                btnDecimal.Flash();
                _engine.InputDecimalSeparator();
                UpdateDisplay();
                e.Handled = true;
                break;

            case '%':
                btnPercent.Flash();
                _engine.ApplyPercent();
                UpdateDisplay();
                e.Handled = true;
                break;

            case '=':
                btnEquals.Flash();
                _engine.Evaluate();
                UpdateDisplay();
                e.Handled = true;
                break;
        }
    }

    private void TriggerOperator(CalculatorOperator op)
    {
        _operatorButtons[op].Flash();
        _engine.InputOperator(op);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        string displayText = _engine.DisplayText;
        lblDisplay.Text = displayText;
        lblDisplay.ForeColor = _engine.HasError ? ErrorDisplayColor : NormalDisplayColor;
        lblExpression.Text = _engine.ExpressionText;

        AdjustDisplayFontSize(displayText);

        CalculatorOperator? activeOp = _engine.ActiveOperator;
        foreach (KeyValuePair<CalculatorOperator, RoundedButton> pair in _operatorButtons)
        {
            pair.Value.IsActive = activeOp.HasValue && pair.Key == activeOp.Value;
        }
    }

    private void AdjustDisplayFontSize(string text)
    {
        int maxWidth = Math.Max(40, lblDisplay.Width - 4);
        Font selectedFont = _displayFonts[^1];

        foreach (Font candidate in _displayFonts)
        {
            Size measured = TextRenderer.MeasureText(
                text,
                candidate,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            if (measured.Width <= maxWidth)
            {
                selectedFont = candidate;
                break;
            }
        }

        if (!ReferenceEquals(lblDisplay.Font, selectedFont))
        {
            lblDisplay.Font = selectedFont;
        }
    }

    private void CopyResultToClipboard()
    {
        string text = _engine.CopyableText;
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        try
        {
            Clipboard.SetText(text);
            string previousExpression = _engine.ExpressionText;
            lblExpression.Text = string.IsNullOrEmpty(previousExpression)
                ? "Kopyalandı"
                : $"{previousExpression}  •  Kopyalandı";
        }
        catch
        {
            // Pano başka bir işlem tarafından kilitliyse sessizce geç
        }
    }

    private void PasteFromClipboard()
    {
        try
        {
            if (Clipboard.ContainsText() && _engine.TryPaste(Clipboard.GetText()))
            {
                UpdateDisplay();
            }
        }
        catch
        {
            // Pano erişimi başarısız olursa sessizce geç
        }
    }

    private void TryEnableDarkTitleBar()
    {
        try
        {
            int useDarkMode = 1;
            int result = DwmSetWindowAttribute(
                Handle,
                DwmwaUseImmersiveDarkMode,
                ref useDarkMode,
                sizeof(int));

            if (result != 0)
            {
                DwmSetWindowAttribute(
                    Handle,
                    DwmwaUseImmersiveDarkModeBefore20H1,
                    ref useDarkMode,
                    sizeof(int));
            }
        }
        catch
        {
            // Eski Windows sürümlerinde varsayılan başlık çubuğu kullanılır
        }
    }

    private void ApplyGeneratedIcon()
    {
        try
        {
            using var bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using GraphicsPath bgPath = RoundedButton.CreateRoundedRectPath(
                    new RectangleF(1f, 1f, 30f, 30f),
                    8f);
                using var bgBrush = new SolidBrush(Color.FromArgb(79, 70, 229));
                g.FillPath(bgBrush, bgPath);

                using var pen = new Pen(Color.White, 2.2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };

                // + (sol üst)
                g.DrawLine(pen, 7f, 10f, 13f, 10f);
                g.DrawLine(pen, 10f, 7f, 10f, 13f);

                // − (sağ üst)
                g.DrawLine(pen, 19f, 10f, 25f, 10f);

                // × (sol alt)
                g.DrawLine(pen, 7.5f, 19.5f, 12.5f, 24.5f);
                g.DrawLine(pen, 12.5f, 19.5f, 7.5f, 24.5f);

                // = (sağ alt)
                g.DrawLine(pen, 19f, 20.5f, 25f, 20.5f);
                g.DrawLine(pen, 19f, 23.5f, 25f, 23.5f);
            }

            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using Icon tempIcon = Icon.FromHandle(hIcon);
                _generatedIcon = (Icon)tempIcon.Clone();
                Icon = _generatedIcon;
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }
        catch
        {
            // Varsayılan uygulama simgesi kullanılır
        }
    }

    private void DisposeCachedResources()
    {
        if (_displayFonts is not null)
        {
            foreach (Font font in _displayFonts)
            {
                font.Dispose();
            }
        }

        _generatedIcon?.Dispose();
        _generatedIcon = null;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(
        IntPtr hwnd,
        int attr,
        ref int attrValue,
        int attrSize);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
