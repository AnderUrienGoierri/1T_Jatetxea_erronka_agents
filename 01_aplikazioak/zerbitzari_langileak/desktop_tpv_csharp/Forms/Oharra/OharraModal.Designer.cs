namespace Jatetxea.Desktop.Forms;

partial class OharraModal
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
        lblTitulua = new Label();
        lblPlaterIzena = new Label();
        tblBody = new TableLayoutPanel();
        lblPresetsTit = new Label();
        pnlPresets = new FlowLayoutPanel();
        lblIdatziTit = new Label();
        lblKaraktereak = new Label();
        txtOharra = new TextBox();
        pnlBehekoa = new Panel();
        tblBehekoa = new TableLayoutPanel();
        btnGorde = new Button();
        btnKendu = new Button();
        btnUtzi = new Button();
        pnlGoiburua.SuspendLayout();
        tblGoiburua.SuspendLayout();
        tblBody.SuspendLayout();
        pnlBehekoa.SuspendLayout();
        tblBehekoa.SuspendLayout();
        SuspendLayout();
        // 
        // pnlGoiburua
        // 
        pnlGoiburua.BackColor = Color.FromArgb(248, 250, 252);
        pnlGoiburua.Controls.Add(tblGoiburua);
        pnlGoiburua.Dock = DockStyle.Top;
        pnlGoiburua.Name = "pnlGoiburua";
        pnlGoiburua.Padding = new Padding(24, 12, 24, 12);
        pnlGoiburua.Size = new Size(720, 76);
        pnlGoiburua.TabIndex = 0;
        // 
        // tblGoiburua
        // 
        tblGoiburua.ColumnCount = 1;
        tblGoiburua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGoiburua.Controls.Add(lblTitulua, 0, 0);
        tblGoiburua.Controls.Add(lblPlaterIzena, 0, 1);
        tblGoiburua.Dock = DockStyle.Fill;
        tblGoiburua.Name = "tblGoiburua";
        tblGoiburua.RowCount = 2;
        tblGoiburua.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblGoiburua.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        // 
        // lblTitulua
        // 
        lblTitulua.Dock = DockStyle.Fill;
        lblTitulua.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblTitulua.ForeColor = Color.FromArgb(30, 41, 59);
        lblTitulua.Name = "lblTitulua";
        lblTitulua.TabIndex = 0;
        lblTitulua.Text = "Plateraren Oharra / Adierazpena";
        lblTitulua.TextAlign = ContentAlignment.MiddleLeft;
        lblTitulua.UseCompatibleTextRendering = false;
        // 
        // lblPlaterIzena
        // 
        lblPlaterIzena.Dock = DockStyle.Fill;
        lblPlaterIzena.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPlaterIzena.ForeColor = Color.FromArgb(136, 19, 55);
        lblPlaterIzena.Name = "lblPlaterIzena";
        lblPlaterIzena.TabIndex = 1;
        lblPlaterIzena.Text = "Plateraren Izena";
        lblPlaterIzena.TextAlign = ContentAlignment.MiddleLeft;
        lblPlaterIzena.UseCompatibleTextRendering = false;
        // 
        // tblBody
        // 
        tblBody.ColumnCount = 2;
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblBody.Controls.Add(lblPresetsTit, 0, 0);
        tblBody.Controls.Add(pnlPresets, 0, 1);
        tblBody.Controls.Add(lblIdatziTit, 0, 2);
        tblBody.Controls.Add(lblKaraktereak, 1, 2);
        tblBody.Controls.Add(txtOharra, 0, 3);
        tblBody.Dock = DockStyle.Fill;
        tblBody.Name = "tblBody";
        tblBody.Padding = new Padding(24, 14, 24, 14);
        tblBody.RowCount = 4;
        tblBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblBody.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tblBody.SetColumnSpan(lblPresetsTit, 2);
        tblBody.SetColumnSpan(pnlPresets, 2);
        tblBody.SetColumnSpan(txtOharra, 2);
        // 
        // lblPresetsTit
        // 
        lblPresetsTit.AutoSize = true;
        lblPresetsTit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPresetsTit.ForeColor = Color.FromArgb(71, 85, 105);
        lblPresetsTit.Margin = new Padding(0, 0, 0, 6);
        lblPresetsTit.Name = "lblPresetsTit";
        lblPresetsTit.TabIndex = 1;
        lblPresetsTit.Text = "Aukera azkarrak (ukitu gehitzeko edo kentzeko):";
        lblPresetsTit.TextAlign = ContentAlignment.MiddleLeft;
        lblPresetsTit.UseCompatibleTextRendering = false;
        // 
        // pnlPresets
        // 
        pnlPresets.AutoScroll = true;
        pnlPresets.Dock = DockStyle.Fill;
        pnlPresets.Margin = new Padding(0, 0, 0, 10);
        pnlPresets.Name = "pnlPresets";
        pnlPresets.TabIndex = 2;
        // 
        // lblIdatziTit
        // 
        lblIdatziTit.AutoSize = true;
        lblIdatziTit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblIdatziTit.ForeColor = Color.FromArgb(71, 85, 105);
        lblIdatziTit.Margin = new Padding(0, 0, 12, 6);
        lblIdatziTit.Name = "lblIdatziTit";
        lblIdatziTit.TabIndex = 3;
        lblIdatziTit.Text = "Adierazpen pertsonalizatua (sukalderako/barrarako):";
        lblIdatziTit.TextAlign = ContentAlignment.MiddleLeft;
        lblIdatziTit.UseCompatibleTextRendering = false;
        // 
        // lblKaraktereak
        // 
        lblKaraktereak.Anchor = AnchorStyles.Right;
        lblKaraktereak.AutoSize = true;
        lblKaraktereak.Font = new Font("Segoe UI", 8.5F);
        lblKaraktereak.ForeColor = Color.FromArgb(148, 163, 184);
        lblKaraktereak.Margin = new Padding(0, 0, 0, 6);
        lblKaraktereak.Name = "lblKaraktereak";
        lblKaraktereak.TabIndex = 4;
        lblKaraktereak.Text = "0 / 150 karaktere";
        lblKaraktereak.TextAlign = ContentAlignment.MiddleRight;
        lblKaraktereak.UseCompatibleTextRendering = false;
        // 
        // txtOharra
        // 
        txtOharra.BorderStyle = BorderStyle.FixedSingle;
        txtOharra.Dock = DockStyle.Fill;
        txtOharra.Font = new Font("Segoe UI", 11F);
        txtOharra.Margin = new Padding(0);
        txtOharra.MaxLength = 150;
        txtOharra.Multiline = true;
        txtOharra.Name = "txtOharra";
        txtOharra.PlaceholderText = "Idatzi hemen eskaera berezia (adib: gazta gutxi, piperrik gabe...)";
        txtOharra.ScrollBars = ScrollBars.Vertical;
        txtOharra.TabIndex = 5;
        // 
        // pnlBehekoa
        // 
        pnlBehekoa.BackColor = Color.FromArgb(248, 250, 252);
        pnlBehekoa.Controls.Add(tblBehekoa);
        pnlBehekoa.Dock = DockStyle.Bottom;
        pnlBehekoa.Name = "pnlBehekoa";
        pnlBehekoa.Padding = new Padding(24, 14, 24, 14);
        pnlBehekoa.Size = new Size(720, 78);
        pnlBehekoa.TabIndex = 6;
        // 
        // tblBehekoa
        // 
        tblBehekoa.ColumnCount = 3;
        tblBehekoa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        tblBehekoa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tblBehekoa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        tblBehekoa.Controls.Add(btnGorde, 0, 0);
        tblBehekoa.Controls.Add(btnKendu, 1, 0);
        tblBehekoa.Controls.Add(btnUtzi, 2, 0);
        tblBehekoa.Dock = DockStyle.Fill;
        tblBehekoa.Name = "tblBehekoa";
        tblBehekoa.RowCount = 1;
        tblBehekoa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // btnGorde
        // 
        btnGorde.BackColor = Color.FromArgb(136, 19, 55);
        btnGorde.Cursor = Cursors.Hand;
        btnGorde.Dock = DockStyle.Fill;
        btnGorde.FlatAppearance.BorderSize = 0;
        btnGorde.FlatStyle = FlatStyle.Flat;
        btnGorde.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnGorde.ForeColor = Color.White;
        btnGorde.Margin = new Padding(0, 0, 10, 0);
        btnGorde.Name = "btnGorde";
        btnGorde.TabIndex = 0;
        btnGorde.Text = "GORDE OHARRA";
        btnGorde.UseVisualStyleBackColor = false;
        // 
        // btnKendu
        // 
        btnKendu.BackColor = Color.FromArgb(254, 242, 242);
        btnKendu.Cursor = Cursors.Hand;
        btnKendu.Dock = DockStyle.Fill;
        btnKendu.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        btnKendu.FlatStyle = FlatStyle.Flat;
        btnKendu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnKendu.ForeColor = Color.FromArgb(220, 38, 38);
        btnKendu.Margin = new Padding(0, 0, 10, 0);
        btnKendu.Name = "btnKendu";
        btnKendu.TabIndex = 1;
        btnKendu.Text = "Ezabatu Oharra";
        btnKendu.UseVisualStyleBackColor = false;
        // 
        // btnUtzi
        // 
        btnUtzi.BackColor = Color.FromArgb(241, 245, 249);
        btnUtzi.Cursor = Cursors.Hand;
        btnUtzi.DialogResult = DialogResult.Cancel;
        btnUtzi.Dock = DockStyle.Fill;
        btnUtzi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnUtzi.FlatStyle = FlatStyle.Flat;
        btnUtzi.Font = new Font("Segoe UI", 10.5F);
        btnUtzi.ForeColor = Color.FromArgb(71, 85, 105);
        btnUtzi.Margin = new Padding(0);
        btnUtzi.Name = "btnUtzi";
        btnUtzi.TabIndex = 2;
        btnUtzi.Text = "Utzi";
        btnUtzi.UseVisualStyleBackColor = false;
        // 
        // OharraModal
        // 
        AcceptButton = btnGorde;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = btnUtzi;
        ClientSize = new Size(720, 520);
        Controls.Add(tblBody);
        Controls.Add(pnlBehekoa);
        Controls.Add(pnlGoiburua);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(600, 460);
        Name = "OharraModal";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Plateraren Oharra / Adierazpena";
        WindowState = FormWindowState.Normal;
        pnlGoiburua.ResumeLayout(false);
        tblGoiburua.ResumeLayout(false);
        tblBody.ResumeLayout(false);
        tblBody.PerformLayout();
        pnlBehekoa.ResumeLayout(false);
        tblBehekoa.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlGoiburua;
    private TableLayoutPanel tblGoiburua;
    private Label lblTitulua;
    private Label lblPlaterIzena;
    private TableLayoutPanel tblBody;
    private Label lblPresetsTit;
    private FlowLayoutPanel pnlPresets;
    private Label lblIdatziTit;
    private Label lblKaraktereak;
    private TextBox txtOharra;
    private Panel pnlBehekoa;
    private TableLayoutPanel tblBehekoa;
    private Button btnGorde;
    private Button btnKendu;
    private Button btnUtzi;
}
