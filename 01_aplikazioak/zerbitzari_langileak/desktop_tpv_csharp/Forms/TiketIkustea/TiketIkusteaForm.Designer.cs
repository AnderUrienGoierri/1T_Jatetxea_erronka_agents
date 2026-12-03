namespace Jatetxea.Desktop.Forms;

partial class TiketIkusteaForm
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
        pnlGoiburua = new Panel();
        tblGoiburua = new TableLayoutPanel();
        lblTit = new Label();
        lblSub = new Label();
        pnlBehea = new Panel();
        tblBehea = new TableLayoutPanel();
        flowBeheaEzkerra = new FlowLayoutPanel();
        btnGorde = new Button();
        btnInprimatu = new Button();
        btnItxi = new Button();
        pnlKutxa = new Panel();
        tblKutxa = new TableLayoutPanel();
        _txtTiket = new TextBox();
        pnlGoiburua.SuspendLayout();
        tblGoiburua.SuspendLayout();
        pnlBehea.SuspendLayout();
        tblBehea.SuspendLayout();
        flowBeheaEzkerra.SuspendLayout();
        pnlKutxa.SuspendLayout();
        tblKutxa.SuspendLayout();
        SuspendLayout();
        // 
        // pnlGoiburua
        // 
        pnlGoiburua.BackColor = Color.FromArgb(22, 101, 52);
        pnlGoiburua.Controls.Add(tblGoiburua);
        pnlGoiburua.Dock = DockStyle.Top;
        pnlGoiburua.Name = "pnlGoiburua";
        pnlGoiburua.Padding = new Padding(24, 14, 24, 14);
        pnlGoiburua.Size = new Size(680, 84);
        pnlGoiburua.TabIndex = 0;
        // 
        // tblGoiburua
        // 
        tblGoiburua.ColumnCount = 1;
        tblGoiburua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGoiburua.Controls.Add(lblTit, 0, 0);
        tblGoiburua.Controls.Add(lblSub, 0, 1);
        tblGoiburua.Dock = DockStyle.Fill;
        tblGoiburua.Name = "tblGoiburua";
        tblGoiburua.RowCount = 2;
        tblGoiburua.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblGoiburua.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        // 
        // lblTit
        // 
        lblTit.Dock = DockStyle.Fill;
        lblTit.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblTit.ForeColor = Color.White;
        lblTit.Name = "lblTit";
        lblTit.TabIndex = 0;
        lblTit.Text = "ORDAINKETA ONARTUA - TIKET FISKALA";
        lblTit.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblSub
        // 
        lblSub.Dock = DockStyle.Fill;
        lblSub.Font = new Font("Segoe UI", 9.5F);
        lblSub.ForeColor = Color.FromArgb(220, 252, 231);
        lblSub.Name = "lblSub";
        lblSub.TabIndex = 1;
        lblSub.Text = "Tiket Zenbakia: ...";
        lblSub.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlBehea
        // 
        pnlBehea.BackColor = Color.White;
        pnlBehea.Controls.Add(tblBehea);
        pnlBehea.Dock = DockStyle.Bottom;
        pnlBehea.Name = "pnlBehea";
        pnlBehea.Padding = new Padding(20, 12, 20, 12);
        pnlBehea.Size = new Size(680, 70);
        pnlBehea.TabIndex = 1;
        // 
        // tblBehea
        // 
        tblBehea.ColumnCount = 3;
        tblBehea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblBehea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblBehea.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblBehea.Controls.Add(flowBeheaEzkerra, 0, 0);
        tblBehea.Controls.Add(btnItxi, 2, 0);
        tblBehea.Dock = DockStyle.Fill;
        tblBehea.Name = "tblBehea";
        tblBehea.RowCount = 1;
        tblBehea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // flowBeheaEzkerra
        // 
        flowBeheaEzkerra.Anchor = AnchorStyles.Left;
        flowBeheaEzkerra.AutoSize = true;
        flowBeheaEzkerra.Controls.Add(btnGorde);
        flowBeheaEzkerra.Controls.Add(btnInprimatu);
        flowBeheaEzkerra.FlowDirection = FlowDirection.LeftToRight;
        flowBeheaEzkerra.Margin = new Padding(0);
        flowBeheaEzkerra.Name = "flowBeheaEzkerra";
        flowBeheaEzkerra.WrapContents = false;
        // 
        // btnGorde
        // 
        btnGorde.BackColor = Color.FromArgb(241, 245, 249);
        btnGorde.Cursor = Cursors.Hand;
        btnGorde.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnGorde.FlatStyle = FlatStyle.Flat;
        btnGorde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGorde.ForeColor = Color.FromArgb(30, 41, 59);
        btnGorde.Margin = new Padding(0, 2, 10, 2);
        btnGorde.Name = "btnGorde";
        btnGorde.Size = new Size(165, 42);
        btnGorde.TabIndex = 0;
        btnGorde.Text = "Gorde Tiketa (.txt)";
        btnGorde.UseVisualStyleBackColor = false;
        // 
        // btnInprimatu
        // 
        btnInprimatu.BackColor = Color.FromArgb(136, 19, 55);
        btnInprimatu.Cursor = Cursors.Hand;
        btnInprimatu.FlatAppearance.BorderSize = 0;
        btnInprimatu.FlatStyle = FlatStyle.Flat;
        btnInprimatu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnInprimatu.ForeColor = Color.White;
        btnInprimatu.Margin = new Padding(0, 2, 0, 2);
        btnInprimatu.Name = "btnInprimatu";
        btnInprimatu.Size = new Size(175, 42);
        btnInprimatu.TabIndex = 1;
        btnInprimatu.Text = "Inprimatu (ESC/POS)";
        btnInprimatu.UseVisualStyleBackColor = false;
        // 
        // btnItxi
        // 
        btnItxi.Anchor = AnchorStyles.Right;
        btnItxi.BackColor = Color.FromArgb(71, 85, 105);
        btnItxi.Cursor = Cursors.Hand;
        btnItxi.FlatAppearance.BorderSize = 0;
        btnItxi.FlatStyle = FlatStyle.Flat;
        btnItxi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnItxi.ForeColor = Color.White;
        btnItxi.Margin = new Padding(10, 2, 0, 2);
        btnItxi.Name = "btnItxi";
        btnItxi.Size = new Size(100, 42);
        btnItxi.TabIndex = 2;
        btnItxi.Text = "Itxi";
        btnItxi.UseVisualStyleBackColor = false;
        // 
        // pnlKutxa
        // 
        pnlKutxa.BackColor = Color.FromArgb(241, 245, 249);
        pnlKutxa.Controls.Add(tblKutxa);
        pnlKutxa.Dock = DockStyle.Fill;
        pnlKutxa.Name = "pnlKutxa";
        pnlKutxa.Padding = new Padding(20, 16, 20, 16);
        pnlKutxa.TabIndex = 2;
        // 
        // tblKutxa (Tiketa erdian zentratzeko 3 zutabeko sareta)
        // 
        tblKutxa.ColumnCount = 3;
        tblKutxa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblKutxa.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 520F));
        tblKutxa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblKutxa.Controls.Add(_txtTiket, 1, 0);
        tblKutxa.Dock = DockStyle.Fill;
        tblKutxa.Name = "tblKutxa";
        tblKutxa.RowCount = 1;
        tblKutxa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // _txtTiket
        // 
        _txtTiket.BackColor = Color.White;
        _txtTiket.Dock = DockStyle.Fill;
        _txtTiket.Font = new Font("Consolas", 10F);
        _txtTiket.ForeColor = Color.FromArgb(15, 23, 42);
        _txtTiket.Multiline = true;
        _txtTiket.Name = "_txtTiket";
        _txtTiket.ReadOnly = true;
        _txtTiket.ScrollBars = ScrollBars.Both;
        _txtTiket.TabIndex = 0;
        // 
        // TiketIkusteaForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        AcceptButton = btnItxi;
        BackColor = Color.FromArgb(248, 250, 252);
        CancelButton = btnItxi;
        ClientSize = new Size(680, 700);
        Controls.Add(pnlKutxa);
        Controls.Add(pnlBehea);
        Controls.Add(pnlGoiburua);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(560, 520);
        Name = "TiketIkusteaForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "T1 Jatetxea - Tiket Fiskala";
        WindowState = FormWindowState.Normal;
        pnlGoiburua.ResumeLayout(false);
        tblGoiburua.ResumeLayout(false);
        pnlBehea.ResumeLayout(false);
        tblBehea.ResumeLayout(false);
        tblBehea.PerformLayout();
        flowBeheaEzkerra.ResumeLayout(false);
        pnlKutxa.ResumeLayout(false);
        tblKutxa.ResumeLayout(false);
        tblKutxa.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlGoiburua;
    private TableLayoutPanel tblGoiburua;
    private Label lblTit;
    private Label lblSub;
    private Panel pnlBehea;
    private TableLayoutPanel tblBehea;
    private FlowLayoutPanel flowBeheaEzkerra;
    private Button btnGorde;
    private Button btnInprimatu;
    private Button btnItxi;
    private Panel pnlKutxa;
    private TableLayoutPanel tblKutxa;
    private TextBox _txtTiket;
}
