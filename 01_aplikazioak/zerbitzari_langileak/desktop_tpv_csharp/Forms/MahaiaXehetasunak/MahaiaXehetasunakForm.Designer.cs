namespace Jatetxea.Desktop.Forms;

partial class MahaiaXehetasunakForm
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
        btnAtzera = new Button();
        lblMahaiaTit = new Label();
        lblZerbitzaria = new Label();
        pnlEgoeraChanger = new FlowLayoutPanel();
        lblEgoeraEtiketa = new Label();
        btnEgoeraLibre = new Button();
        btnEgoeraOkupatuta = new Button();
        btnEgoeraGarbitzen = new Button();
        splitMain = new SplitContainer();
        pnlEskuina = new Panel();
        pnlSummaryCard = new Panel();
        tblSummary = new TableLayoutPanel();
        lblSummaryTitle = new Label();
        pnlDividerSummary = new Panel();
        lblAzpitotala = new Label();
        lblBez = new Label();
        lblGuztira = new Label();
        lblEgoeraOrokorra = new Label();
        pnlActions = new Panel();
        tblActions = new TableLayoutPanel();
        btnSukalderaBidali = new Button();
        btnGehituEskaera = new Button();
        btnGehituKontua = new Button();
        btnKontuaEskatu = new Button();
        btnAldatuMahaiaz = new Button();
        pnlEzkerra = new Panel();
        pnlTicketCard = new Panel();
        pnlTicketLines = new Panel();
        pnlEskaeraInfoBar = new Panel();
        lblLerroLaburpena = new Label();
        lblEskaeraInfo = new Label();
        pnlKontuakGoiburua = new Panel();
        flowKontuFitxak = new FlowLayoutPanel();
        pnlTopBar.SuspendLayout();
        tblTopBar.SuspendLayout();
        pnlEgoeraChanger.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlEskuina.SuspendLayout();
        pnlSummaryCard.SuspendLayout();
        tblSummary.SuspendLayout();
        pnlActions.SuspendLayout();
        tblActions.SuspendLayout();
        pnlEzkerra.SuspendLayout();
        pnlTicketCard.SuspendLayout();
        pnlEskaeraInfoBar.SuspendLayout();
        pnlKontuakGoiburua.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopBar (POS Tablet estiloko goiburu moldagarria)
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(tblTopBar);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Padding = new Padding(16, 12, 16, 12);
        pnlTopBar.Size = new Size(1280, 84);
        pnlTopBar.TabIndex = 0;
        // 
        // tblTopBar
        // 
        tblTopBar.ColumnCount = 4;
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.Controls.Add(btnAtzera, 0, 0);
        tblTopBar.Controls.Add(lblMahaiaTit, 1, 0);
        tblTopBar.Controls.Add(lblZerbitzaria, 2, 0);
        tblTopBar.Controls.Add(pnlEgoeraChanger, 3, 0);
        tblTopBar.Dock = DockStyle.Fill;
        tblTopBar.Name = "tblTopBar";
        tblTopBar.RowCount = 1;
        tblTopBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTopBar.TabIndex = 0;
        // 
        // btnAtzera ("< Mahaiak")
        // 
        btnAtzera.Anchor = AnchorStyles.Left;
        btnAtzera.BackColor = Color.White;
        btnAtzera.Cursor = Cursors.Hand;
        btnAtzera.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAtzera.FlatStyle = FlatStyle.Flat;
        btnAtzera.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnAtzera.ForeColor = Color.FromArgb(51, 65, 85);
        btnAtzera.Margin = new Padding(0, 4, 12, 4);
        btnAtzera.Name = "btnAtzera";
        btnAtzera.Size = new Size(138, 42);
        btnAtzera.TabIndex = 0;
        btnAtzera.Text = "< Mahaiak";
        btnAtzera.TextAlign = ContentAlignment.MiddleCenter;
        btnAtzera.UseVisualStyleBackColor = false;
        // 
        // lblMahaiaTit ("T1 Jatetxea - Mahaia 4")
        // 
        lblMahaiaTit.Anchor = AnchorStyles.Left;
        lblMahaiaTit.AutoSize = true;
        lblMahaiaTit.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblMahaiaTit.ForeColor = Color.FromArgb(136, 19, 55);
        lblMahaiaTit.Margin = new Padding(0, 0, 12, 0);
        lblMahaiaTit.Name = "lblMahaiaTit";
        lblMahaiaTit.TabIndex = 1;
        lblMahaiaTit.Text = "T1 JATETXEA · MAHAIA 4";
        lblMahaiaTit.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblZerbitzaria
        // 
        lblZerbitzaria.Dock = DockStyle.Fill;
        lblZerbitzaria.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblZerbitzaria.ForeColor = Color.FromArgb(71, 85, 105);
        lblZerbitzaria.Margin = new Padding(4, 0, 12, 0);
        lblZerbitzaria.Name = "lblZerbitzaria";
        lblZerbitzaria.TabIndex = 2;
        lblZerbitzaria.Text = "Zerbitzaria: Ane G. (4 pax)";
        lblZerbitzaria.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pnlEgoeraChanger (FlowLayoutPanel moldagarria)
        // 
        pnlEgoeraChanger.Anchor = AnchorStyles.Right;
        pnlEgoeraChanger.AutoSize = true;
        pnlEgoeraChanger.BackColor = Color.White;
        pnlEgoeraChanger.Controls.Add(lblEgoeraEtiketa);
        pnlEgoeraChanger.Controls.Add(btnEgoeraLibre);
        pnlEgoeraChanger.Controls.Add(btnEgoeraOkupatuta);
        pnlEgoeraChanger.Controls.Add(btnEgoeraGarbitzen);
        pnlEgoeraChanger.FlowDirection = FlowDirection.LeftToRight;
        pnlEgoeraChanger.Margin = new Padding(0);
        pnlEgoeraChanger.Name = "pnlEgoeraChanger";
        pnlEgoeraChanger.TabIndex = 3;
        pnlEgoeraChanger.WrapContents = false;
        // 
        // lblEgoeraEtiketa
        // 
        lblEgoeraEtiketa.Anchor = AnchorStyles.Left;
        lblEgoeraEtiketa.AutoSize = true;
        lblEgoeraEtiketa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEgoeraEtiketa.ForeColor = Color.FromArgb(71, 85, 105);
        lblEgoeraEtiketa.Margin = new Padding(0, 0, 8, 0);
        lblEgoeraEtiketa.Name = "lblEgoeraEtiketa";
        lblEgoeraEtiketa.TabIndex = 0;
        lblEgoeraEtiketa.Text = "Egoera:";
        lblEgoeraEtiketa.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnEgoeraLibre
        // 
        btnEgoeraLibre.Cursor = Cursors.Hand;
        btnEgoeraLibre.FlatStyle = FlatStyle.Flat;
        btnEgoeraLibre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEgoeraLibre.Margin = new Padding(0, 4, 6, 4);
        btnEgoeraLibre.Name = "btnEgoeraLibre";
        btnEgoeraLibre.Size = new Size(100, 40);
        btnEgoeraLibre.TabIndex = 1;
        btnEgoeraLibre.Text = "Libre";
        btnEgoeraLibre.UseVisualStyleBackColor = false;
        // 
        // btnEgoeraOkupatuta
        // 
        btnEgoeraOkupatuta.Cursor = Cursors.Hand;
        btnEgoeraOkupatuta.FlatStyle = FlatStyle.Flat;
        btnEgoeraOkupatuta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEgoeraOkupatuta.Margin = new Padding(0, 4, 6, 4);
        btnEgoeraOkupatuta.Name = "btnEgoeraOkupatuta";
        btnEgoeraOkupatuta.Size = new Size(118, 40);
        btnEgoeraOkupatuta.TabIndex = 2;
        btnEgoeraOkupatuta.Text = "Okupatuta";
        btnEgoeraOkupatuta.UseVisualStyleBackColor = false;
        // 
        // btnEgoeraGarbitzen
        // 
        btnEgoeraGarbitzen.Cursor = Cursors.Hand;
        btnEgoeraGarbitzen.FlatStyle = FlatStyle.Flat;
        btnEgoeraGarbitzen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEgoeraGarbitzen.Margin = new Padding(0, 4, 0, 4);
        btnEgoeraGarbitzen.Name = "btnEgoeraGarbitzen";
        btnEgoeraGarbitzen.Size = new Size(122, 40);
        btnEgoeraGarbitzen.TabIndex = 3;
        btnEgoeraGarbitzen.Text = "Garbitzeko";
        btnEgoeraGarbitzen.UseVisualStyleBackColor = false;
        // 
        // splitMain (SplitContainer: bereizle mugikorra ezkerra/eskuina)
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel2;
        splitMain.Name = "splitMain";
        splitMain.SplitterWidth = 6;
        splitMain.TabIndex = 1;
        splitMain.Panel1.Controls.Add(pnlEzkerra);
        splitMain.Panel2.Controls.Add(pnlEskuina);
        // 
        // pnlEskuina (Ekintza botoiak eta laburpena)
        // 
        pnlEskuina.AutoScroll = true;
        pnlEskuina.BackColor = Color.FromArgb(248, 250, 252);
        pnlEskuina.Controls.Add(pnlActions);
        pnlEskuina.Controls.Add(pnlSummaryCard);
        pnlEskuina.Dock = DockStyle.Fill;
        pnlEskuina.Name = "pnlEskuina";
        pnlEskuina.Padding = new Padding(14, 16, 20, 16);
        pnlEskuina.TabIndex = 0;
        // 
        // pnlSummaryCard
        // 
        pnlSummaryCard.BackColor = Color.White;
        pnlSummaryCard.Controls.Add(tblSummary);
        pnlSummaryCard.Dock = DockStyle.Top;
        pnlSummaryCard.Name = "pnlSummaryCard";
        pnlSummaryCard.Padding = new Padding(18, 14, 18, 14);
        pnlSummaryCard.Size = new Size(388, 230);
        pnlSummaryCard.TabIndex = 0;
        // 
        // tblSummary
        // 
        tblSummary.ColumnCount = 1;
        tblSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSummary.Controls.Add(lblSummaryTitle, 0, 0);
        tblSummary.Controls.Add(pnlDividerSummary, 0, 1);
        tblSummary.Controls.Add(lblAzpitotala, 0, 2);
        tblSummary.Controls.Add(lblBez, 0, 3);
        tblSummary.Controls.Add(lblGuztira, 0, 4);
        tblSummary.Controls.Add(lblEgoeraOrokorra, 0, 5);
        tblSummary.Dock = DockStyle.Fill;
        tblSummary.Name = "tblSummary";
        tblSummary.RowCount = 6;
        tblSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
        tblSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblSummary.TabIndex = 0;
        // 
        // lblSummaryTitle
        // 
        lblSummaryTitle.Dock = DockStyle.Fill;
        lblSummaryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSummaryTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblSummaryTitle.Margin = new Padding(0, 0, 0, 4);
        lblSummaryTitle.Name = "lblSummaryTitle";
        lblSummaryTitle.Size = new Size(352, 26);
        lblSummaryTitle.TabIndex = 0;
        lblSummaryTitle.Text = "KONTUAREN LABURPENA";
        lblSummaryTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlDividerSummary
        // 
        pnlDividerSummary.BackColor = Color.FromArgb(226, 232, 240);
        pnlDividerSummary.Dock = DockStyle.Top;
        pnlDividerSummary.Height = 1;
        pnlDividerSummary.Margin = new Padding(0, 4, 0, 5);
        pnlDividerSummary.Name = "pnlDividerSummary";
        pnlDividerSummary.TabIndex = 1;
        // 
        // lblAzpitotala
        // 
        lblAzpitotala.Dock = DockStyle.Fill;
        lblAzpitotala.Font = new Font("Segoe UI", 10.5F);
        lblAzpitotala.ForeColor = Color.FromArgb(71, 85, 105);
        lblAzpitotala.Margin = new Padding(0, 2, 0, 2);
        lblAzpitotala.Name = "lblAzpitotala";
        lblAzpitotala.Size = new Size(352, 24);
        lblAzpitotala.TabIndex = 2;
        lblAzpitotala.Text = "Azpitotala:  54,55 €";
        lblAzpitotala.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblBez
        // 
        lblBez.Dock = DockStyle.Fill;
        lblBez.Font = new Font("Segoe UI", 10F);
        lblBez.ForeColor = Color.FromArgb(100, 116, 139);
        lblBez.Margin = new Padding(0, 2, 0, 4);
        lblBez.Name = "lblBez";
        lblBez.Size = new Size(352, 24);
        lblBez.TabIndex = 3;
        lblBez.Text = "BEZ (%10 barne):  5,45 €";
        lblBez.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblGuztira
        // 
        lblGuztira.Dock = DockStyle.Fill;
        lblGuztira.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
        lblGuztira.ForeColor = Color.FromArgb(30, 41, 59);
        lblGuztira.Margin = new Padding(0, 4, 0, 6);
        lblGuztira.Name = "lblGuztira";
        lblGuztira.Size = new Size(352, 38);
        lblGuztira.TabIndex = 4;
        lblGuztira.Text = "GUZTIRA:  60,00 €";
        lblGuztira.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblEgoeraOrokorra
        // 
        lblEgoeraOrokorra.Dock = DockStyle.Fill;
        lblEgoeraOrokorra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEgoeraOrokorra.ForeColor = Color.FromArgb(180, 83, 9);
        lblEgoeraOrokorra.Margin = new Padding(0, 4, 0, 0);
        lblEgoeraOrokorra.Name = "lblEgoeraOrokorra";
        lblEgoeraOrokorra.TabIndex = 5;
        lblEgoeraOrokorra.Text = "Platerak sukaldera bidaltzeke daude";
        lblEgoeraOrokorra.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlActions
        // 
        pnlActions.AutoScroll = true;
        pnlActions.Controls.Add(tblActions);
        pnlActions.Dock = DockStyle.Fill;
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(0, 12, 0, 0);
        pnlActions.TabIndex = 1;
        // 
        // tblActions
        // 
        tblActions.AutoSize = true;
        tblActions.ColumnCount = 1;
        tblActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblActions.Controls.Add(btnSukalderaBidali, 0, 0);
        tblActions.Controls.Add(btnGehituEskaera, 0, 1);
        tblActions.Controls.Add(btnGehituKontua, 0, 2);
        tblActions.Controls.Add(btnKontuaEskatu, 0, 3);
        tblActions.Controls.Add(btnAldatuMahaiaz, 0, 4);
        tblActions.Dock = DockStyle.Top;
        tblActions.Name = "tblActions";
        tblActions.RowCount = 5;
        tblActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        tblActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tblActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tblActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tblActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tblActions.TabIndex = 0;
        // 
        // btnSukalderaBidali ("SUKALDERA BIDALI")
        // 
        btnSukalderaBidali.BackColor = Color.FromArgb(22, 101, 52);
        btnSukalderaBidali.Cursor = Cursors.Hand;
        btnSukalderaBidali.Dock = DockStyle.Fill;
        btnSukalderaBidali.FlatAppearance.BorderSize = 0;
        btnSukalderaBidali.FlatStyle = FlatStyle.Flat;
        btnSukalderaBidali.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        btnSukalderaBidali.ForeColor = Color.White;
        btnSukalderaBidali.Margin = new Padding(0, 0, 0, 8);
        btnSukalderaBidali.Name = "btnSukalderaBidali";
        btnSukalderaBidali.TabIndex = 0;
        btnSukalderaBidali.Text = "SUKALDERA BIDALI";
        btnSukalderaBidali.UseVisualStyleBackColor = false;
        // 
        // btnGehituEskaera ("+ PRODUKTUAK GEHITU")
        // 
        btnGehituEskaera.BackColor = Color.FromArgb(136, 19, 55);
        btnGehituEskaera.Cursor = Cursors.Hand;
        btnGehituEskaera.Dock = DockStyle.Fill;
        btnGehituEskaera.FlatAppearance.BorderSize = 0;
        btnGehituEskaera.FlatStyle = FlatStyle.Flat;
        btnGehituEskaera.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnGehituEskaera.ForeColor = Color.White;
        btnGehituEskaera.Margin = new Padding(0, 0, 0, 8);
        btnGehituEskaera.Name = "btnGehituEskaera";
        btnGehituEskaera.TabIndex = 1;
        btnGehituEskaera.Text = "+ PRODUKTUAK GEHITU";
        btnGehituEskaera.UseVisualStyleBackColor = false;
        // 
        // btnGehituKontua ("+ KONTU BERRIA (Banatua)")
        // 
        btnGehituKontua.BackColor = Color.White;
        btnGehituKontua.Cursor = Cursors.Hand;
        btnGehituKontua.Dock = DockStyle.Fill;
        btnGehituKontua.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnGehituKontua.FlatStyle = FlatStyle.Flat;
        btnGehituKontua.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnGehituKontua.ForeColor = Color.FromArgb(15, 118, 110);
        btnGehituKontua.Margin = new Padding(0, 0, 0, 8);
        btnGehituKontua.Name = "btnGehituKontua";
        btnGehituKontua.TabIndex = 2;
        btnGehituKontua.Text = "+ KONTU BERRIA (Mahaikide Banatua)";
        btnGehituKontua.UseVisualStyleBackColor = false;
        // 
        // btnKontuaEskatu ("KONTUA ESKATU / KOBRATU")
        // 
        btnKontuaEskatu.BackColor = Color.FromArgb(241, 245, 249);
        btnKontuaEskatu.Cursor = Cursors.Hand;
        btnKontuaEskatu.Dock = DockStyle.Fill;
        btnKontuaEskatu.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnKontuaEskatu.FlatStyle = FlatStyle.Flat;
        btnKontuaEskatu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnKontuaEskatu.ForeColor = Color.FromArgb(30, 41, 59);
        btnKontuaEskatu.Margin = new Padding(0, 0, 0, 8);
        btnKontuaEskatu.Name = "btnKontuaEskatu";
        btnKontuaEskatu.TabIndex = 3;
        btnKontuaEskatu.Text = "KONTUA ESKATU / KOBRATU";
        btnKontuaEskatu.UseVisualStyleBackColor = false;
        // 
        // btnAldatuMahaiaz ("Aldatu Mahaiaz")
        // 
        btnAldatuMahaiaz.BackColor = Color.FromArgb(248, 250, 252);
        btnAldatuMahaiaz.Cursor = Cursors.Hand;
        btnAldatuMahaiaz.Dock = DockStyle.Fill;
        btnAldatuMahaiaz.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnAldatuMahaiaz.FlatStyle = FlatStyle.Flat;
        btnAldatuMahaiaz.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAldatuMahaiaz.ForeColor = Color.FromArgb(100, 116, 139);
        btnAldatuMahaiaz.Margin = new Padding(0);
        btnAldatuMahaiaz.Name = "btnAldatuMahaiaz";
        btnAldatuMahaiaz.TabIndex = 4;
        btnAldatuMahaiaz.Text = "Aldatu Mahaiaz";
        btnAldatuMahaiaz.UseVisualStyleBackColor = false;
        // 
        // pnlEzkerra (Kontuak eta Eskaera lerroak - Dock Fill)
        // 
        pnlEzkerra.Controls.Add(pnlTicketCard);
        pnlEzkerra.Controls.Add(pnlEskaeraInfoBar);
        pnlEzkerra.Controls.Add(pnlKontuakGoiburua);
        pnlEzkerra.Dock = DockStyle.Fill;
        pnlEzkerra.Name = "pnlEzkerra";
        pnlEzkerra.Padding = new Padding(20, 16, 12, 20);
        pnlEzkerra.TabIndex = 0;
        // 
        // pnlTicketCard (Plateren zerrendaren kaxa)
        // 
        pnlTicketCard.BackColor = Color.White;
        pnlTicketCard.Controls.Add(pnlTicketLines);
        pnlTicketCard.Dock = DockStyle.Fill;
        pnlTicketCard.Name = "pnlTicketCard";
        pnlTicketCard.Padding = new Padding(12);
        pnlTicketCard.TabIndex = 2;
        // 
        // pnlTicketLines (Scrollable lerroen zerrenda)
        // 
        pnlTicketLines.AutoScroll = true;
        pnlTicketLines.Dock = DockStyle.Fill;
        pnlTicketLines.Name = "pnlTicketLines";
        pnlTicketLines.Padding = new Padding(4);
        pnlTicketLines.TabIndex = 0;
        // 
        // pnlEskaeraInfoBar (Egoera laburpen barra)
        // 
        pnlEskaeraInfoBar.BackColor = Color.FromArgb(241, 245, 249);
        pnlEskaeraInfoBar.Controls.Add(lblLerroLaburpena);
        pnlEskaeraInfoBar.Controls.Add(lblEskaeraInfo);
        pnlEskaeraInfoBar.Dock = DockStyle.Top;
        pnlEskaeraInfoBar.Name = "pnlEskaeraInfoBar";
        pnlEskaeraInfoBar.Size = new Size(790, 48);
        pnlEskaeraInfoBar.TabIndex = 1;
        // 
        // lblLerroLaburpena
        // 
        lblLerroLaburpena.AutoSize = true;
        lblLerroLaburpena.Dock = DockStyle.Right;
        lblLerroLaburpena.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLerroLaburpena.ForeColor = Color.FromArgb(100, 116, 139);
        lblLerroLaburpena.Name = "lblLerroLaburpena";
        lblLerroLaburpena.TabIndex = 1;
        lblLerroLaburpena.Text = "3 plater (1 Zai · 2 Martxan · 0 Eginda)";
        lblLerroLaburpena.TextAlign = ContentAlignment.MiddleRight;
        lblLerroLaburpena.UseCompatibleTextRendering = false;
        // 
        // lblEskaeraInfo
        // 
        lblEskaeraInfo.Dock = DockStyle.Fill;
        lblEskaeraInfo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblEskaeraInfo.ForeColor = Color.FromArgb(30, 41, 59);
        lblEskaeraInfo.Name = "lblEskaeraInfo";
        lblEskaeraInfo.TabIndex = 0;
        lblEskaeraInfo.Text = "1. Kontua: Eskaera #1 · Egoera: Sukaldean";
        lblEskaeraInfo.TextAlign = ContentAlignment.MiddleLeft;
        lblEskaeraInfo.UseCompatibleTextRendering = false;
        // 
        // pnlKontuakGoiburua (Kontu fitxak - FlowLayoutPanel)
        // 
        pnlKontuakGoiburua.BackColor = Color.White;
        pnlKontuakGoiburua.Controls.Add(flowKontuFitxak);
        pnlKontuakGoiburua.Dock = DockStyle.Top;
        pnlKontuakGoiburua.Name = "pnlKontuakGoiburua";
        pnlKontuakGoiburua.Padding = new Padding(6, 4, 6, 4);
        pnlKontuakGoiburua.Size = new Size(790, 56);
        pnlKontuakGoiburua.TabIndex = 0;
        // 
        // flowKontuFitxak
        // 
        flowKontuFitxak.AutoScroll = true;
        flowKontuFitxak.Dock = DockStyle.Fill;
        flowKontuFitxak.Name = "flowKontuFitxak";
        flowKontuFitxak.TabIndex = 0;
        flowKontuFitxak.WrapContents = false;
        // 
        // MahaiaXehetasunakForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1280, 800);
        Controls.Add(splitMain);
        Controls.Add(pnlTopBar);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(920, 600);
        Name = "MahaiaXehetasunakForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "T1 Jatetxea - Mahaiaren Xehetasunak";
        WindowState = FormWindowState.Maximized;
        pnlTopBar.ResumeLayout(false);
        tblTopBar.ResumeLayout(false);
        tblTopBar.PerformLayout();
        pnlEgoeraChanger.ResumeLayout(false);
        pnlEgoeraChanger.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlEskuina.ResumeLayout(false);
        pnlSummaryCard.ResumeLayout(false);
        tblSummary.ResumeLayout(false);
        tblSummary.PerformLayout();
        pnlActions.ResumeLayout(false);
        pnlActions.PerformLayout();
        tblActions.ResumeLayout(false);
        pnlEzkerra.ResumeLayout(false);
        pnlTicketCard.ResumeLayout(false);
        pnlEskaeraInfoBar.ResumeLayout(false);
        pnlEskaeraInfoBar.PerformLayout();
        pnlKontuakGoiburua.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlTopBar;
    private TableLayoutPanel tblTopBar;
    private Button btnAtzera;
    private Label lblMahaiaTit;
    private Label lblZerbitzaria;
    private FlowLayoutPanel pnlEgoeraChanger;
    private Label lblEgoeraEtiketa;
    private Button btnEgoeraLibre;
    private Button btnEgoeraOkupatuta;
    private Button btnEgoeraGarbitzen;
    private SplitContainer splitMain;
    private Panel pnlEskuina;
    private Panel pnlSummaryCard;
    private TableLayoutPanel tblSummary;
    private Label lblSummaryTitle;
    private Panel pnlDividerSummary;
    private Label lblAzpitotala;
    private Label lblBez;
    private Label lblGuztira;
    private Label lblEgoeraOrokorra;
    private Panel pnlActions;
    private TableLayoutPanel tblActions;
    private Button btnSukalderaBidali;
    private Button btnGehituEskaera;
    private Button btnGehituKontua;
    private Button btnKontuaEskatu;
    private Button btnAldatuMahaiaz;
    private Panel pnlEzkerra;
    private Panel pnlKontuakGoiburua;
    private FlowLayoutPanel flowKontuFitxak;
    private Panel pnlEskaeraInfoBar;
    private Label lblEskaeraInfo;
    private Label lblLerroLaburpena;
    private Panel pnlTicketCard;
    private Panel pnlTicketLines;
}
