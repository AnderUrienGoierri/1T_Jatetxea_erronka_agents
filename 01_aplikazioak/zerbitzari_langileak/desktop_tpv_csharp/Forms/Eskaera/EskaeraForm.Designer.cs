namespace Jatetxea.Desktop.Forms;

partial class EskaeraForm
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
        pnlTopBar = new Panel();
        tblTopBar = new TableLayoutPanel();
        lblZerbitzaria = new Label();
        lblMahaiaTit = new Label();
        btnAtzera = new Button();
        splitMain = new SplitContainer();
        pnlPlaterak = new FlowLayoutPanel();
        pnlKategoriaIzenburua = new Panel();
        lblKategoriaAktiboa = new Label();
        pnlKategoriak = new FlowLayoutPanel();
        btnKatEdariak = new Button();
        btnKatHastekoak = new Button();
        btnKatHaragiak = new Button();
        btnKatPostreak = new Button();
        btnKatGuztiak = new Button();
        pnlLaburpena = new Panel();
        tblLaburpena = new TableLayoutPanel();
        btnBidali = new Button();
        lblGuztira = new Label();
        lblBez = new Label();
        lblAzpitotala = new Label();
        pnlKarritoa = new FlowLayoutPanel();
        pnlKomandaGoiburua = new Panel();
        lblKomandaTit = new Label();
        pnlTopBar.SuspendLayout();
        tblTopBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlKategoriaIzenburua.SuspendLayout();
        pnlKategoriak.SuspendLayout();
        pnlLaburpena.SuspendLayout();
        tblLaburpena.SuspendLayout();
        pnlKomandaGoiburua.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopBar (Goiko barra ardo-ilun/zuria - TableLayoutPanel moldagarria)
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(tblTopBar);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Padding = new Padding(16, 12, 16, 12);
        pnlTopBar.Size = new Size(1280, 80);
        pnlTopBar.TabIndex = 0;
        // 
        // tblTopBar
        // 
        tblTopBar.ColumnCount = 3;
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblTopBar.Controls.Add(btnAtzera, 0, 0);
        tblTopBar.Controls.Add(lblMahaiaTit, 1, 0);
        tblTopBar.Controls.Add(lblZerbitzaria, 2, 0);
        tblTopBar.Dock = DockStyle.Fill;
        tblTopBar.Name = "tblTopBar";
        tblTopBar.RowCount = 1;
        tblTopBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTopBar.TabIndex = 0;
        // 
        // lblZerbitzaria
        // 
        lblZerbitzaria.Dock = DockStyle.Fill;
        lblZerbitzaria.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblZerbitzaria.ForeColor = Color.FromArgb(71, 85, 105);
        lblZerbitzaria.Margin = new Padding(12, 0, 0, 0);
        lblZerbitzaria.Name = "lblZerbitzaria";
        lblZerbitzaria.TabIndex = 2;
        lblZerbitzaria.Text = "Zerbitzaria: Ane G. (4 pax)";
        lblZerbitzaria.TextAlign = ContentAlignment.MiddleRight;
        lblZerbitzaria.UseCompatibleTextRendering = false;
        // 
        // lblMahaiaTit
        // 
        lblMahaiaTit.Anchor = AnchorStyles.Left;
        lblMahaiaTit.AutoSize = true;
        lblMahaiaTit.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblMahaiaTit.ForeColor = Color.FromArgb(136, 19, 55);
        lblMahaiaTit.Margin = new Padding(0, 0, 12, 0);
        lblMahaiaTit.Name = "lblMahaiaTit";
        lblMahaiaTit.TabIndex = 1;
        lblMahaiaTit.Text = "T1 Jatetxea - Mahaia 4";
        lblMahaiaTit.TextAlign = ContentAlignment.MiddleLeft;
        lblMahaiaTit.UseCompatibleTextRendering = false;
        // 
        // btnAtzera ("< Mahaiak")
        // 
        btnAtzera.Anchor = AnchorStyles.Left;
        btnAtzera.BackColor = Color.FromArgb(241, 245, 249);
        btnAtzera.Cursor = Cursors.Hand;
        btnAtzera.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAtzera.FlatStyle = FlatStyle.Flat;
        btnAtzera.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnAtzera.ForeColor = Color.FromArgb(51, 65, 85);
        btnAtzera.Margin = new Padding(0, 4, 14, 4);
        btnAtzera.Name = "btnAtzera";
        btnAtzera.Size = new Size(148, 42);
        btnAtzera.TabIndex = 0;
        btnAtzera.Text = "< Mahaiak";
        btnAtzera.TextAlign = ContentAlignment.MiddleCenter;
        btnAtzera.UseCompatibleTextRendering = false;
        btnAtzera.UseVisualStyleBackColor = false;
        // 
        // splitMain (Ezkerra Platerak, Eskuina Komanda)
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel2;
        splitMain.IsSplitterFixed = false;
        splitMain.Location = new Point(0, 84);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1 (Ezkerra: Kategoriak eta Platerak)
        // 
        splitMain.Panel1.BackColor = Color.FromArgb(248, 250, 252);
        splitMain.Panel1.Controls.Add(pnlPlaterak);
        splitMain.Panel1.Controls.Add(pnlKategoriaIzenburua);
        splitMain.Panel1.Controls.Add(pnlKategoriak);
        splitMain.Panel1.Padding = new Padding(16, 12, 16, 12);
        // 
        // splitMain.Panel2 (Eskuina: Komandaren laburpena eta Sortu)
        // 
        splitMain.Panel2.BackColor = Color.White;
        splitMain.Panel2.Controls.Add(pnlKarritoa);
        splitMain.Panel2.Controls.Add(pnlLaburpena);
        splitMain.Panel2.Controls.Add(pnlKomandaGoiburua);
        splitMain.Panel2.Padding = new Padding(14);
        splitMain.Size = new Size(1280, 716);
        splitMain.TabIndex = 1;
        // 
        // pnlPlaterak (Produktuen txartelen flow panela)
        // 
        pnlPlaterak.AutoScroll = true;
        pnlPlaterak.Dock = DockStyle.Fill;
        pnlPlaterak.Location = new Point(20, 118);
        pnlPlaterak.Name = "pnlPlaterak";
        pnlPlaterak.Size = new Size(820, 582);
        pnlPlaterak.TabIndex = 2;
        // 
        // pnlKategoriaIzenburua ("EDARIAK")
        // 
        pnlKategoriaIzenburua.Controls.Add(lblKategoriaAktiboa);
        pnlKategoriaIzenburua.Dock = DockStyle.Top;
        pnlKategoriaIzenburua.Location = new Point(20, 68);
        pnlKategoriaIzenburua.Name = "pnlKategoriaIzenburua";
        pnlKategoriaIzenburua.Size = new Size(820, 50);
        pnlKategoriaIzenburua.TabIndex = 1;
        // 
        // lblKategoriaAktiboa ("EDARIAK")
        // 
        lblKategoriaAktiboa.Dock = DockStyle.Left;
        lblKategoriaAktiboa.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKategoriaAktiboa.ForeColor = Color.FromArgb(30, 41, 59);
        lblKategoriaAktiboa.Location = new Point(0, 0);
        lblKategoriaAktiboa.Name = "lblKategoriaAktiboa";
        lblKategoriaAktiboa.Size = new Size(350, 50);
        lblKategoriaAktiboa.TabIndex = 0;
        lblKategoriaAktiboa.Text = "EDARIAK";
        lblKategoriaAktiboa.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlKategoriak (EDARIAK, HASTEKOAK, HARAGIAK, POSTREAK...)
        // 
        pnlKategoriak.AutoScroll = true;
        pnlKategoriak.Controls.Add(btnKatEdariak);
        pnlKategoriak.Controls.Add(btnKatHastekoak);
        pnlKategoriak.Controls.Add(btnKatHaragiak);
        pnlKategoriak.Controls.Add(btnKatPostreak);
        pnlKategoriak.Controls.Add(btnKatGuztiak);
        pnlKategoriak.Dock = DockStyle.Top;
        pnlKategoriak.Location = new Point(20, 14);
        pnlKategoriak.Name = "pnlKategoriak";
        pnlKategoriak.Padding = new Padding(0, 4, 0, 4);
        pnlKategoriak.Size = new Size(820, 58);
        pnlKategoriak.TabIndex = 0;
        pnlKategoriak.WrapContents = false;
        // 
        // btnKatEdariak
        // 
        btnKatEdariak.BackColor = Color.White;
        btnKatEdariak.Cursor = Cursors.Hand;
        btnKatEdariak.FlatAppearance.BorderSize = 0;
        btnKatEdariak.FlatStyle = FlatStyle.Flat;
        btnKatEdariak.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnKatEdariak.ForeColor = Color.FromArgb(136, 19, 55);
        btnKatEdariak.Location = new Point(0, 0);
        btnKatEdariak.Margin = new Padding(0, 0, 10, 0);
        btnKatEdariak.Name = "btnKatEdariak";
        btnKatEdariak.Padding = new Padding(12, 0, 12, 0);
        btnKatEdariak.Size = new Size(140, 48);
        btnKatEdariak.TabIndex = 0;
        btnKatEdariak.Text = "Edariak";
        btnKatEdariak.UseVisualStyleBackColor = false;
        // 
        // btnKatHastekoak
        // 
        btnKatHastekoak.BackColor = Color.White;
        btnKatHastekoak.Cursor = Cursors.Hand;
        btnKatHastekoak.FlatAppearance.BorderSize = 0;
        btnKatHastekoak.FlatStyle = FlatStyle.Flat;
        btnKatHastekoak.Font = new Font("Segoe UI", 11F);
        btnKatHastekoak.ForeColor = Color.FromArgb(100, 116, 139);
        btnKatHastekoak.Location = new Point(150, 0);
        btnKatHastekoak.Margin = new Padding(0, 0, 10, 0);
        btnKatHastekoak.Name = "btnKatHastekoak";
        btnKatHastekoak.Padding = new Padding(12, 0, 12, 0);
        btnKatHastekoak.Size = new Size(150, 48);
        btnKatHastekoak.TabIndex = 1;
        btnKatHastekoak.Text = "Hastekoak";
        btnKatHastekoak.UseVisualStyleBackColor = false;
        // 
        // btnKatHaragiak
        // 
        btnKatHaragiak.BackColor = Color.White;
        btnKatHaragiak.Cursor = Cursors.Hand;
        btnKatHaragiak.FlatAppearance.BorderSize = 0;
        btnKatHaragiak.FlatStyle = FlatStyle.Flat;
        btnKatHaragiak.Font = new Font("Segoe UI", 11F);
        btnKatHaragiak.ForeColor = Color.FromArgb(100, 116, 139);
        btnKatHaragiak.Location = new Point(310, 0);
        btnKatHaragiak.Margin = new Padding(0, 0, 10, 0);
        btnKatHaragiak.Name = "btnKatHaragiak";
        btnKatHaragiak.Padding = new Padding(12, 0, 12, 0);
        btnKatHaragiak.Size = new Size(140, 48);
        btnKatHaragiak.TabIndex = 2;
        btnKatHaragiak.Text = "Haragiak";
        btnKatHaragiak.UseVisualStyleBackColor = false;
        // 
        // btnKatPostreak
        // 
        btnKatPostreak.BackColor = Color.White;
        btnKatPostreak.Cursor = Cursors.Hand;
        btnKatPostreak.FlatAppearance.BorderSize = 0;
        btnKatPostreak.FlatStyle = FlatStyle.Flat;
        btnKatPostreak.Font = new Font("Segoe UI", 11F);
        btnKatPostreak.ForeColor = Color.FromArgb(100, 116, 139);
        btnKatPostreak.Location = new Point(460, 0);
        btnKatPostreak.Margin = new Padding(0, 0, 10, 0);
        btnKatPostreak.Name = "btnKatPostreak";
        btnKatPostreak.Padding = new Padding(12, 0, 12, 0);
        btnKatPostreak.Size = new Size(140, 48);
        btnKatPostreak.TabIndex = 3;
        btnKatPostreak.Text = "Postreak";
        btnKatPostreak.UseVisualStyleBackColor = false;
        // 
        // btnKatGuztiak
        // 
        btnKatGuztiak.BackColor = Color.White;
        btnKatGuztiak.Cursor = Cursors.Hand;
        btnKatGuztiak.FlatAppearance.BorderSize = 0;
        btnKatGuztiak.FlatStyle = FlatStyle.Flat;
        btnKatGuztiak.Font = new Font("Segoe UI", 11F);
        btnKatGuztiak.ForeColor = Color.FromArgb(100, 116, 139);
        btnKatGuztiak.Location = new Point(610, 0);
        btnKatGuztiak.Margin = new Padding(0, 0, 10, 0);
        btnKatGuztiak.Name = "btnKatGuztiak";
        btnKatGuztiak.Padding = new Padding(12, 0, 12, 0);
        btnKatGuztiak.Size = new Size(130, 48);
        btnKatGuztiak.TabIndex = 4;
        btnKatGuztiak.Text = "Guztiak";
        btnKatGuztiak.UseVisualStyleBackColor = false;
        // 
        // pnlLaburpena (Beheko totalak eta ESKAERA SORTU botoia - TableLayoutPanel)
        // 
        pnlLaburpena.Controls.Add(tblLaburpena);
        pnlLaburpena.Dock = DockStyle.Bottom;
        pnlLaburpena.Name = "pnlLaburpena";
        pnlLaburpena.Padding = new Padding(4, 8, 4, 4);
        pnlLaburpena.Size = new Size(400, 178);
        pnlLaburpena.TabIndex = 2;
        // 
        // tblLaburpena
        // 
        tblLaburpena.ColumnCount = 1;
        tblLaburpena.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblLaburpena.Controls.Add(lblAzpitotala, 0, 0);
        tblLaburpena.Controls.Add(lblBez, 0, 1);
        tblLaburpena.Controls.Add(lblGuztira, 0, 2);
        tblLaburpena.Controls.Add(btnBidali, 0, 3);
        tblLaburpena.Dock = DockStyle.Fill;
        tblLaburpena.Name = "tblLaburpena";
        tblLaburpena.RowCount = 4;
        tblLaburpena.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblLaburpena.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblLaburpena.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblLaburpena.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblLaburpena.TabIndex = 0;
        // 
        // btnBidali ("ESKAERA SORTU")
        // 
        btnBidali.BackColor = Color.FromArgb(136, 19, 55);
        btnBidali.Cursor = Cursors.Hand;
        btnBidali.Dock = DockStyle.Fill;
        btnBidali.FlatAppearance.BorderSize = 0;
        btnBidali.FlatStyle = FlatStyle.Flat;
        btnBidali.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        btnBidali.ForeColor = Color.White;
        btnBidali.Margin = new Padding(0, 8, 0, 0);
        btnBidali.Name = "btnBidali";
        btnBidali.TabIndex = 3;
        btnBidali.Text = "ESKAERA SORTU";
        btnBidali.UseVisualStyleBackColor = false;
        // 
        // lblGuztira ("Guztira: 43.45 €")
        // 
        lblGuztira.Dock = DockStyle.Fill;
        lblGuztira.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblGuztira.ForeColor = Color.FromArgb(30, 41, 59);
        lblGuztira.Margin = new Padding(0, 4, 0, 4);
        lblGuztira.Name = "lblGuztira";
        lblGuztira.Size = new Size(392, 34);
        lblGuztira.TabIndex = 2;
        lblGuztira.Text = "Guztira:  0.00 €";
        lblGuztira.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblBez ("BEZ (%10): 3.95 €")
        // 
        lblBez.Dock = DockStyle.Fill;
        lblBez.Font = new Font("Segoe UI", 10.5F);
        lblBez.ForeColor = Color.FromArgb(100, 116, 139);
        lblBez.Margin = new Padding(0, 2, 0, 2);
        lblBez.Name = "lblBez";
        lblBez.Size = new Size(392, 24);
        lblBez.TabIndex = 1;
        lblBez.Text = "BEZ (%10):  0.00 €";
        lblBez.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblAzpitotala ("Azpitotala: 39.50 €")
        // 
        lblAzpitotala.Dock = DockStyle.Fill;
        lblAzpitotala.Font = new Font("Segoe UI", 10.5F);
        lblAzpitotala.ForeColor = Color.FromArgb(100, 116, 139);
        lblAzpitotala.Margin = new Padding(0, 2, 0, 2);
        lblAzpitotala.Name = "lblAzpitotala";
        lblAzpitotala.Size = new Size(392, 24);
        lblAzpitotala.TabIndex = 0;
        lblAzpitotala.Text = "Azpitotala:  0.00 €";
        lblAzpitotala.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlKarritoa (Aukeratutako produktuen zerrenda oharrekin)
        // 
        pnlKarritoa.AutoScroll = true;
        pnlKarritoa.Dock = DockStyle.Fill;
        pnlKarritoa.FlowDirection = FlowDirection.TopDown;
        pnlKarritoa.Location = new Point(16, 58);
        pnlKarritoa.Name = "pnlKarritoa";
        pnlKarritoa.Size = new Size(424, 432);
        pnlKarritoa.TabIndex = 1;
        pnlKarritoa.WrapContents = false;
        // 
        // pnlKomandaGoiburua ("ESKAERA - Mahaia 4")
        // 
        pnlKomandaGoiburua.Controls.Add(lblKomandaTit);
        pnlKomandaGoiburua.Dock = DockStyle.Top;
        pnlKomandaGoiburua.Location = new Point(16, 16);
        pnlKomandaGoiburua.Name = "pnlKomandaGoiburua";
        pnlKomandaGoiburua.Size = new Size(424, 44);
        pnlKomandaGoiburua.TabIndex = 0;
        // 
        // lblKomandaTit
        // 
        lblKomandaTit.Dock = DockStyle.Fill;
        lblKomandaTit.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblKomandaTit.ForeColor = Color.FromArgb(30, 41, 59);
        lblKomandaTit.Location = new Point(0, 0);
        lblKomandaTit.Name = "lblKomandaTit";
        lblKomandaTit.Size = new Size(424, 44);
        lblKomandaTit.TabIndex = 0;
        lblKomandaTit.Text = "ESKAERA - Mahaia 4";
        lblKomandaTit.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // EskaeraForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1280, 800);
        Controls.Add(splitMain);
        Controls.Add(pnlTopBar);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(900, 600);
        Name = "EskaeraForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "T1 Jatetxea - Eskaera Berria";
        WindowState = FormWindowState.Maximized;
        pnlTopBar.ResumeLayout(false);
        tblTopBar.ResumeLayout(false);
        tblTopBar.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlKategoriaIzenburua.ResumeLayout(false);
        pnlKategoriak.ResumeLayout(false);
        pnlLaburpena.ResumeLayout(false);
        tblLaburpena.ResumeLayout(false);
        tblLaburpena.PerformLayout();
        pnlKomandaGoiburua.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlTopBar;
    private TableLayoutPanel tblTopBar;
    private Button btnAtzera;
    private Label lblMahaiaTit;
    private Label lblZerbitzaria;
    private SplitContainer splitMain;
    private FlowLayoutPanel pnlKategoriak;
    private Button btnKatEdariak;
    private Button btnKatHastekoak;
    private Button btnKatHaragiak;
    private Button btnKatPostreak;
    private Button btnKatGuztiak;
    private Panel pnlKategoriaIzenburua;
    private Label lblKategoriaAktiboa;
    private FlowLayoutPanel pnlPlaterak;
    private Panel pnlKomandaGoiburua;
    private Label lblKomandaTit;
    private FlowLayoutPanel pnlKarritoa;
    private Panel pnlLaburpena;
    private TableLayoutPanel tblLaburpena;
    private Label lblAzpitotala;
    private Label lblBez;
    private Label lblGuztira;
    private Button btnBidali;
}

