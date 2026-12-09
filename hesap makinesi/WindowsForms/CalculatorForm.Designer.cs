using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using HesapMakinesi.Controls;

namespace HesapMakinesi;

partial class CalculatorForm
{
    private IContainer? components;
    private RoundedPanel displayPanel = null!;
    private Label lblExpression = null!;
    private Label lblDisplay = null!;
    private TableLayoutPanel buttonGrid = null!;
    private ToolTip toolTip = null!;

    private RoundedButton btnClear = null!;
    private RoundedButton btnBackspace = null!;
    private RoundedButton btnPercent = null!;
    private RoundedButton btnDivide = null!;

    private RoundedButton btn7 = null!;
    private RoundedButton btn8 = null!;
    private RoundedButton btn9 = null!;
    private RoundedButton btnMultiply = null!;

    private RoundedButton btn4 = null!;
    private RoundedButton btn5 = null!;
    private RoundedButton btn6 = null!;
    private RoundedButton btnSubtract = null!;

    private RoundedButton btn1 = null!;
    private RoundedButton btn2 = null!;
    private RoundedButton btn3 = null!;
    private RoundedButton btnAdd = null!;

    private RoundedButton btnToggleSign = null!;
    private RoundedButton btn0 = null!;
    private RoundedButton btnDecimal = null!;
    private RoundedButton btnEquals = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        toolTip = new ToolTip(components);
        displayPanel = new RoundedPanel();
        lblDisplay = new Label();
        lblExpression = new Label();
        buttonGrid = new TableLayoutPanel();

        btnClear = new RoundedButton();
        btnBackspace = new RoundedButton();
        btnPercent = new RoundedButton();
        btnDivide = new RoundedButton();
        btn7 = new RoundedButton();
        btn8 = new RoundedButton();
        btn9 = new RoundedButton();
        btnMultiply = new RoundedButton();
        btn4 = new RoundedButton();
        btn5 = new RoundedButton();
        btn6 = new RoundedButton();
        btnSubtract = new RoundedButton();
        btn1 = new RoundedButton();
        btn2 = new RoundedButton();
        btn3 = new RoundedButton();
        btnAdd = new RoundedButton();
        btnToggleSign = new RoundedButton();
        btn0 = new RoundedButton();
        btnDecimal = new RoundedButton();
        btnEquals = new RoundedButton();

        displayPanel.SuspendLayout();
        buttonGrid.SuspendLayout();
        SuspendLayout();

        // displayPanel
        displayPanel.BackColor = Color.FromArgb(26, 29, 38);
        displayPanel.BorderColor = Color.FromArgb(40, 45, 60);
        displayPanel.BorderThickness = 1F;
        displayPanel.Controls.Add(lblDisplay);
        displayPanel.Controls.Add(lblExpression);
        displayPanel.CornerRadius = 18;
        displayPanel.FillColor = Color.FromArgb(26, 29, 38);
        displayPanel.Location = new Point(16, 16);
        displayPanel.Name = "displayPanel";
        displayPanel.Padding = new Padding(16, 14, 18, 12);
        displayPanel.Size = new Size(316, 128);
        displayPanel.TabIndex = 0;

        // lblExpression
        lblExpression.AutoEllipsis = true;
        lblExpression.BackColor = Color.FromArgb(26, 29, 38);
        lblExpression.Dock = DockStyle.Top;
        lblExpression.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblExpression.ForeColor = Color.FromArgb(138, 148, 166);
        lblExpression.Location = new Point(16, 14);
        lblExpression.Name = "lblExpression";
        lblExpression.Size = new Size(282, 30);
        lblExpression.TabIndex = 0;
        lblExpression.Text = "";
        lblExpression.TextAlign = ContentAlignment.BottomRight;

        // lblDisplay
        lblDisplay.BackColor = Color.FromArgb(26, 29, 38);
        lblDisplay.Dock = DockStyle.Fill;
        lblDisplay.Font = new Font("Segoe UI Semibold", 34F, FontStyle.Regular, GraphicsUnit.Point);
        lblDisplay.ForeColor = Color.FromArgb(248, 250, 252);
        lblDisplay.Location = new Point(16, 44);
        lblDisplay.Name = "lblDisplay";
        lblDisplay.Size = new Size(282, 72);
        lblDisplay.TabIndex = 1;
        lblDisplay.Text = "0";
        lblDisplay.TextAlign = ContentAlignment.BottomRight;

        // buttonGrid
        buttonGrid.BackColor = Color.FromArgb(17, 19, 24);
        buttonGrid.ColumnCount = 4;
        buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        buttonGrid.Controls.Add(btnClear, 0, 0);
        buttonGrid.Controls.Add(btnBackspace, 1, 0);
        buttonGrid.Controls.Add(btnPercent, 2, 0);
        buttonGrid.Controls.Add(btnDivide, 3, 0);
        buttonGrid.Controls.Add(btn7, 0, 1);
        buttonGrid.Controls.Add(btn8, 1, 1);
        buttonGrid.Controls.Add(btn9, 2, 1);
        buttonGrid.Controls.Add(btnMultiply, 3, 1);
        buttonGrid.Controls.Add(btn4, 0, 2);
        buttonGrid.Controls.Add(btn5, 1, 2);
        buttonGrid.Controls.Add(btn6, 2, 2);
        buttonGrid.Controls.Add(btnSubtract, 3, 2);
        buttonGrid.Controls.Add(btn1, 0, 3);
        buttonGrid.Controls.Add(btn2, 1, 3);
        buttonGrid.Controls.Add(btn3, 2, 3);
        buttonGrid.Controls.Add(btnAdd, 3, 3);
        buttonGrid.Controls.Add(btnToggleSign, 0, 4);
        buttonGrid.Controls.Add(btn0, 1, 4);
        buttonGrid.Controls.Add(btnDecimal, 2, 4);
        buttonGrid.Controls.Add(btnEquals, 3, 4);
        buttonGrid.Location = new Point(11, 156);
        buttonGrid.Name = "buttonGrid";
        buttonGrid.RowCount = 5;
        buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        buttonGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        buttonGrid.Size = new Size(326, 368);
        buttonGrid.TabIndex = 1;

        // btnClear
        btnClear.CornerRadius = 16;
        btnClear.Dock = DockStyle.Fill;
        btnClear.Margin = new Padding(5);
        btnClear.Name = "btnClear";
        btnClear.TabStop = false;
        btnClear.Text = "C";

        // btnBackspace
        btnBackspace.CornerRadius = 16;
        btnBackspace.Dock = DockStyle.Fill;
        btnBackspace.Margin = new Padding(5);
        btnBackspace.Name = "btnBackspace";
        btnBackspace.TabStop = false;
        btnBackspace.Text = "⌫";

        // btnPercent
        btnPercent.CornerRadius = 16;
        btnPercent.Dock = DockStyle.Fill;
        btnPercent.Margin = new Padding(5);
        btnPercent.Name = "btnPercent";
        btnPercent.TabStop = false;
        btnPercent.Text = "%";

        // btnDivide
        btnDivide.CornerRadius = 16;
        btnDivide.Dock = DockStyle.Fill;
        btnDivide.Margin = new Padding(5);
        btnDivide.Name = "btnDivide";
        btnDivide.TabStop = false;
        btnDivide.Text = "÷";

        // btn7
        btn7.CornerRadius = 16;
        btn7.Dock = DockStyle.Fill;
        btn7.Margin = new Padding(5);
        btn7.Name = "btn7";
        btn7.TabStop = false;
        btn7.Text = "7";

        // btn8
        btn8.CornerRadius = 16;
        btn8.Dock = DockStyle.Fill;
        btn8.Margin = new Padding(5);
        btn8.Name = "btn8";
        btn8.TabStop = false;
        btn8.Text = "8";

        // btn9
        btn9.CornerRadius = 16;
        btn9.Dock = DockStyle.Fill;
        btn9.Margin = new Padding(5);
        btn9.Name = "btn9";
        btn9.TabStop = false;
        btn9.Text = "9";

        // btnMultiply
        btnMultiply.CornerRadius = 16;
        btnMultiply.Dock = DockStyle.Fill;
        btnMultiply.Margin = new Padding(5);
        btnMultiply.Name = "btnMultiply";
        btnMultiply.TabStop = false;
        btnMultiply.Text = "×";

        // btn4
        btn4.CornerRadius = 16;
        btn4.Dock = DockStyle.Fill;
        btn4.Margin = new Padding(5);
        btn4.Name = "btn4";
        btn4.TabStop = false;
        btn4.Text = "4";

        // btn5
        btn5.CornerRadius = 16;
        btn5.Dock = DockStyle.Fill;
        btn5.Margin = new Padding(5);
        btn5.Name = "btn5";
        btn5.TabStop = false;
        btn5.Text = "5";

        // btn6
        btn6.CornerRadius = 16;
        btn6.Dock = DockStyle.Fill;
        btn6.Margin = new Padding(5);
        btn6.Name = "btn6";
        btn6.TabStop = false;
        btn6.Text = "6";

        // btnSubtract
        btnSubtract.CornerRadius = 16;
        btnSubtract.Dock = DockStyle.Fill;
        btnSubtract.Margin = new Padding(5);
        btnSubtract.Name = "btnSubtract";
        btnSubtract.TabStop = false;
        btnSubtract.Text = "−";

        // btn1
        btn1.CornerRadius = 16;
        btn1.Dock = DockStyle.Fill;
        btn1.Margin = new Padding(5);
        btn1.Name = "btn1";
        btn1.TabStop = false;
        btn1.Text = "1";

        // btn2
        btn2.CornerRadius = 16;
        btn2.Dock = DockStyle.Fill;
        btn2.Margin = new Padding(5);
        btn2.Name = "btn2";
        btn2.TabStop = false;
        btn2.Text = "2";

        // btn3
        btn3.CornerRadius = 16;
        btn3.Dock = DockStyle.Fill;
        btn3.Margin = new Padding(5);
        btn3.Name = "btn3";
        btn3.TabStop = false;
        btn3.Text = "3";

        // btnAdd
        btnAdd.CornerRadius = 16;
        btnAdd.Dock = DockStyle.Fill;
        btnAdd.Margin = new Padding(5);
        btnAdd.Name = "btnAdd";
        btnAdd.TabStop = false;
        btnAdd.Text = "+";

        // btnToggleSign
        btnToggleSign.CornerRadius = 16;
        btnToggleSign.Dock = DockStyle.Fill;
        btnToggleSign.Margin = new Padding(5);
        btnToggleSign.Name = "btnToggleSign";
        btnToggleSign.TabStop = false;
        btnToggleSign.Text = "±";

        // btn0
        btn0.CornerRadius = 16;
        btn0.Dock = DockStyle.Fill;
        btn0.Margin = new Padding(5);
        btn0.Name = "btn0";
        btn0.TabStop = false;
        btn0.Text = "0";

        // btnDecimal
        btnDecimal.CornerRadius = 16;
        btnDecimal.Dock = DockStyle.Fill;
        btnDecimal.Margin = new Padding(5);
        btnDecimal.Name = "btnDecimal";
        btnDecimal.TabStop = false;
        btnDecimal.Text = ",";

        // btnEquals
        btnEquals.CornerRadius = 16;
        btnEquals.Dock = DockStyle.Fill;
        btnEquals.Margin = new Padding(5);
        btnEquals.Name = "btnEquals";
        btnEquals.TabStop = false;
        btnEquals.Text = "=";

        // CalculatorForm
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(17, 19, 24);
        ClientSize = new Size(348, 540);
        Controls.Add(buttonGrid);
        Controls.Add(displayPanel);
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MaximizeBox = false;
        Name = "CalculatorForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hesap Makinesi";

        displayPanel.ResumeLayout(false);
        buttonGrid.ResumeLayout(false);
        ResumeLayout(false);
    }
}
