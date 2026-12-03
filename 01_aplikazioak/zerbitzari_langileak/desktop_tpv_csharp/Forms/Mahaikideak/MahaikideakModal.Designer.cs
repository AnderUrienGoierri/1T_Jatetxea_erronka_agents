namespace Jatetxea.Desktop.Forms;

partial class MahaikideakModal
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tblMain = new TableLayoutPanel();
        lblTitulua = new Label();
        lblAzpititulua = new Label();
        pnlSareta = new TableLayoutPanel();
        btnNum1 = new Button();
        btnNum2 = new Button();
        btnNum3 = new Button();
        btnNum4 = new Button();
        btnNum5 = new Button();
        btnNum6 = new Button();
        btnNum7 = new Button();
        btnNum8Plus = new Button();
        pnlStepper = new TableLayoutPanel();
        btnMinus = new Button();
        lblKopuruaTestua = new Label();
        btnPlus = new Button();
        pnlEkintzak = new TableLayoutPanel();
        btnUtzi = new Button();
        btnJarraitu = new Button();
        tblMain.SuspendLayout();
        pnlSareta.SuspendLayout();
        pnlStepper.SuspendLayout();
        pnlEkintzak.SuspendLayout();
        SuspendLayout();
        // 
        // tblMain
        // 
        tblMain.ColumnCount = 1;
        tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblMain.Controls.Add(lblTitulua, 0, 0);
        tblMain.Controls.Add(lblAzpititulua, 0, 1);
        tblMain.Controls.Add(pnlSareta, 0, 2);
        tblMain.Controls.Add(pnlStepper, 0, 3);
        tblMain.Controls.Add(pnlEkintzak, 0, 4);
        tblMain.Dock = DockStyle.Fill;
        tblMain.Name = "tblMain";
        tblMain.Padding = new Padding(24, 18, 24, 18);
        tblMain.RowCount = 5;
        tblMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        // 
        // lblTitulua
        // 
        lblTitulua.Dock = DockStyle.Fill;
        lblTitulua.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitulua.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitulua.Margin = new Padding(0, 0, 0, 2);
        lblTitulua.Name = "lblTitulua";
        lblTitulua.Size = new Size(592, 38);
        lblTitulua.TabIndex = 0;
        lblTitulua.Text = "Mahaia 4 - Mahaikide Kopurua";
        lblTitulua.TextAlign = ContentAlignment.MiddleCenter;
        lblTitulua.UseCompatibleTextRendering = true;
        // 
        // lblAzpititulua
        // 
        lblAzpititulua.Dock = DockStyle.Fill;
        lblAzpititulua.Font = new Font("Segoe UI", 11F);
        lblAzpititulua.ForeColor = Color.FromArgb(100, 116, 139);
        lblAzpititulua.Margin = new Padding(0, 0, 0, 12);
        lblAzpititulua.Name = "lblAzpititulua";
        lblAzpititulua.Size = new Size(592, 26);
        lblAzpititulua.TabIndex = 1;
        lblAzpititulua.Text = "Aukeratu pertsona kopurua";
        lblAzpititulua.TextAlign = ContentAlignment.MiddleCenter;
        lblAzpititulua.UseCompatibleTextRendering = true;
        // 
        // pnlSareta (4x2 botoi handien sareta)
        // 
        pnlSareta.ColumnCount = 4;
        pnlSareta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlSareta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlSareta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlSareta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlSareta.Controls.Add(btnNum1, 0, 0);
        pnlSareta.Controls.Add(btnNum2, 1, 0);
        pnlSareta.Controls.Add(btnNum3, 2, 0);
        pnlSareta.Controls.Add(btnNum4, 3, 0);
        pnlSareta.Controls.Add(btnNum5, 0, 1);
        pnlSareta.Controls.Add(btnNum6, 1, 1);
        pnlSareta.Controls.Add(btnNum7, 2, 1);
        pnlSareta.Controls.Add(btnNum8Plus, 3, 1);
        pnlSareta.Dock = DockStyle.Fill;
        pnlSareta.Margin = new Padding(0, 0, 0, 12);
        pnlSareta.Name = "pnlSareta";
        pnlSareta.RowCount = 2;
        pnlSareta.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        pnlSareta.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        pnlSareta.TabIndex = 2;
        // 
        // btnNum1
        // 
        btnNum1.BackColor = Color.FromArgb(248, 250, 252);
        btnNum1.Cursor = Cursors.Hand;
        btnNum1.Dock = DockStyle.Fill;
        btnNum1.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum1.FlatStyle = FlatStyle.Flat;
        btnNum1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum1.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum1.Margin = new Padding(4);
        btnNum1.Name = "btnNum1";
        btnNum1.TabIndex = 0;
        btnNum1.Text = "1";
        btnNum1.UseVisualStyleBackColor = false;
        // 
        // btnNum2
        // 
        btnNum2.BackColor = Color.FromArgb(248, 250, 252);
        btnNum2.Cursor = Cursors.Hand;
        btnNum2.Dock = DockStyle.Fill;
        btnNum2.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum2.FlatStyle = FlatStyle.Flat;
        btnNum2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum2.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum2.Margin = new Padding(4);
        btnNum2.Name = "btnNum2";
        btnNum2.TabIndex = 1;
        btnNum2.Text = "2";
        btnNum2.UseVisualStyleBackColor = false;
        // 
        // btnNum3
        // 
        btnNum3.BackColor = Color.FromArgb(248, 250, 252);
        btnNum3.Cursor = Cursors.Hand;
        btnNum3.Dock = DockStyle.Fill;
        btnNum3.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum3.FlatStyle = FlatStyle.Flat;
        btnNum3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum3.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum3.Margin = new Padding(4);
        btnNum3.Name = "btnNum3";
        btnNum3.TabIndex = 2;
        btnNum3.Text = "3";
        btnNum3.UseVisualStyleBackColor = false;
        // 
        // btnNum4
        // 
        btnNum4.BackColor = Color.FromArgb(248, 250, 252);
        btnNum4.Cursor = Cursors.Hand;
        btnNum4.Dock = DockStyle.Fill;
        btnNum4.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum4.FlatStyle = FlatStyle.Flat;
        btnNum4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum4.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum4.Margin = new Padding(4);
        btnNum4.Name = "btnNum4";
        btnNum4.TabIndex = 3;
        btnNum4.Text = "4";
        btnNum4.UseVisualStyleBackColor = false;
        // 
        // btnNum5
        // 
        btnNum5.BackColor = Color.FromArgb(248, 250, 252);
        btnNum5.Cursor = Cursors.Hand;
        btnNum5.Dock = DockStyle.Fill;
        btnNum5.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum5.FlatStyle = FlatStyle.Flat;
        btnNum5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum5.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum5.Margin = new Padding(4);
        btnNum5.Name = "btnNum5";
        btnNum5.TabIndex = 4;
        btnNum5.Text = "5";
        btnNum5.UseVisualStyleBackColor = false;
        // 
        // btnNum6
        // 
        btnNum6.BackColor = Color.FromArgb(248, 250, 252);
        btnNum6.Cursor = Cursors.Hand;
        btnNum6.Dock = DockStyle.Fill;
        btnNum6.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum6.FlatStyle = FlatStyle.Flat;
        btnNum6.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum6.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum6.Margin = new Padding(4);
        btnNum6.Name = "btnNum6";
        btnNum6.TabIndex = 5;
        btnNum6.Text = "6";
        btnNum6.UseVisualStyleBackColor = false;
        // 
        // btnNum7
        // 
        btnNum7.BackColor = Color.FromArgb(248, 250, 252);
        btnNum7.Cursor = Cursors.Hand;
        btnNum7.Dock = DockStyle.Fill;
        btnNum7.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum7.FlatStyle = FlatStyle.Flat;
        btnNum7.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum7.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum7.Margin = new Padding(4);
        btnNum7.Name = "btnNum7";
        btnNum7.TabIndex = 6;
        btnNum7.Text = "7";
        btnNum7.UseVisualStyleBackColor = false;
        // 
        // btnNum8Plus
        // 
        btnNum8Plus.BackColor = Color.FromArgb(248, 250, 252);
        btnNum8Plus.Cursor = Cursors.Hand;
        btnNum8Plus.Dock = DockStyle.Fill;
        btnNum8Plus.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnNum8Plus.FlatStyle = FlatStyle.Flat;
        btnNum8Plus.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        btnNum8Plus.ForeColor = Color.FromArgb(30, 41, 59);
        btnNum8Plus.Margin = new Padding(4);
        btnNum8Plus.Name = "btnNum8Plus";
        btnNum8Plus.TabIndex = 7;
        btnNum8Plus.Text = "8+";
        btnNum8Plus.UseVisualStyleBackColor = false;
        // 
        // pnlStepper (- / kopurua / +)
        // 
        pnlStepper.ColumnCount = 3;
        pnlStepper.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        pnlStepper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlStepper.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        pnlStepper.Controls.Add(btnMinus, 0, 0);
        pnlStepper.Controls.Add(lblKopuruaTestua, 1, 0);
        pnlStepper.Controls.Add(btnPlus, 2, 0);
        pnlStepper.Dock = DockStyle.Fill;
        pnlStepper.Margin = new Padding(0, 0, 0, 10);
        pnlStepper.Name = "pnlStepper";
        pnlStepper.RowCount = 1;
        pnlStepper.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlStepper.TabIndex = 3;
        // 
        // btnMinus
        // 
        btnMinus.BackColor = Color.FromArgb(241, 245, 249);
        btnMinus.Cursor = Cursors.Hand;
        btnMinus.Dock = DockStyle.Fill;
        btnMinus.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnMinus.FlatStyle = FlatStyle.Flat;
        btnMinus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        btnMinus.ForeColor = Color.FromArgb(51, 65, 85);
        btnMinus.Margin = new Padding(4);
        btnMinus.Name = "btnMinus";
        btnMinus.TabIndex = 0;
        btnMinus.Text = "-";
        btnMinus.UseVisualStyleBackColor = false;
        // 
        // lblKopuruaTestua
        // 
        lblKopuruaTestua.Dock = DockStyle.Fill;
        lblKopuruaTestua.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKopuruaTestua.ForeColor = Color.FromArgb(30, 41, 59);
        lblKopuruaTestua.Name = "lblKopuruaTestua";
        lblKopuruaTestua.TabIndex = 1;
        lblKopuruaTestua.Text = "4 pertsona";
        lblKopuruaTestua.TextAlign = ContentAlignment.MiddleCenter;
        lblKopuruaTestua.UseCompatibleTextRendering = true;
        // 
        // btnPlus
        // 
        btnPlus.BackColor = Color.FromArgb(241, 245, 249);
        btnPlus.Cursor = Cursors.Hand;
        btnPlus.Dock = DockStyle.Fill;
        btnPlus.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnPlus.FlatStyle = FlatStyle.Flat;
        btnPlus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        btnPlus.ForeColor = Color.FromArgb(51, 65, 85);
        btnPlus.Margin = new Padding(4);
        btnPlus.Name = "btnPlus";
        btnPlus.TabIndex = 2;
        btnPlus.Text = "+";
        btnPlus.UseVisualStyleBackColor = false;
        // 
        // pnlEkintzak (Utzi / Jarraitu)
        // 
        pnlEkintzak.ColumnCount = 2;
        pnlEkintzak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlEkintzak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlEkintzak.Controls.Add(btnUtzi, 0, 0);
        pnlEkintzak.Controls.Add(btnJarraitu, 1, 0);
        pnlEkintzak.Dock = DockStyle.Fill;
        pnlEkintzak.Margin = new Padding(0);
        pnlEkintzak.Name = "pnlEkintzak";
        pnlEkintzak.RowCount = 1;
        pnlEkintzak.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlEkintzak.TabIndex = 4;
        // 
        // btnUtzi
        // 
        btnUtzi.BackColor = Color.FromArgb(241, 245, 249);
        btnUtzi.Cursor = Cursors.Hand;
        btnUtzi.DialogResult = DialogResult.Cancel;
        btnUtzi.Dock = DockStyle.Fill;
        btnUtzi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnUtzi.FlatStyle = FlatStyle.Flat;
        btnUtzi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnUtzi.ForeColor = Color.FromArgb(71, 85, 105);
        btnUtzi.Margin = new Padding(4, 4, 8, 4);
        btnUtzi.Name = "btnUtzi";
        btnUtzi.TabIndex = 0;
        btnUtzi.Text = "Utzi";
        btnUtzi.UseVisualStyleBackColor = false;
        // 
        // btnJarraitu
        // 
        btnJarraitu.BackColor = Color.FromArgb(136, 19, 55);
        btnJarraitu.Cursor = Cursors.Hand;
        btnJarraitu.DialogResult = DialogResult.OK;
        btnJarraitu.Dock = DockStyle.Fill;
        btnJarraitu.FlatAppearance.BorderSize = 0;
        btnJarraitu.FlatStyle = FlatStyle.Flat;
        btnJarraitu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnJarraitu.ForeColor = Color.White;
        btnJarraitu.Margin = new Padding(8, 4, 4, 4);
        btnJarraitu.Name = "btnJarraitu";
        btnJarraitu.TabIndex = 1;
        btnJarraitu.Text = "Jarraitu";
        btnJarraitu.UseVisualStyleBackColor = false;
        // 
        // MahaikideakModal
        // 
        AcceptButton = btnJarraitu;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = btnUtzi;
        ClientSize = new Size(640, 480);
        Controls.Add(tblMain);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(560, 440);
        Name = "MahaikideakModal";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Mahaikide Kopurua";
        WindowState = FormWindowState.Normal;
        tblMain.ResumeLayout(false);
        pnlSareta.ResumeLayout(false);
        pnlStepper.ResumeLayout(false);
        pnlEkintzak.ResumeLayout(false);
        ResumeLayout(false);
    }

    private TableLayoutPanel tblMain;
    private Label lblTitulua;
    private Label lblAzpititulua;
    private TableLayoutPanel pnlSareta;
    private Button btnNum1;
    private Button btnNum2;
    private Button btnNum3;
    private Button btnNum4;
    private Button btnNum5;
    private Button btnNum6;
    private Button btnNum7;
    private Button btnNum8Plus;
    private TableLayoutPanel pnlStepper;
    private Button btnMinus;
    private Label lblKopuruaTestua;
    private Button btnPlus;
    private TableLayoutPanel pnlEkintzak;
    private Button btnUtzi;
    private Button btnJarraitu;
}
