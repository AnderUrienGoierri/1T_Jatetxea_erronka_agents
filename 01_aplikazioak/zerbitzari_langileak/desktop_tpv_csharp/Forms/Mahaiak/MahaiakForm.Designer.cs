namespace Jatetxea.Desktop.Forms;

partial class MahaiakForm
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
        pnlBrandGroup = new FlowLayoutPanel();
        lblLogo = new Label();
        lblBrand = new Label();
        pnlProfile = new FlowLayoutPanel();
        lblAvatarCircle = new Label();
        tblServerInfo = new TableLayoutPanel();
        lblServerName = new Label();
        lblServerStatus = new Label();
        btnErreserbak = new Button();
        btnFreskatu = new Button();
        btnLogout = new Button();
        pnlTabStrip = new FlowLayoutPanel();
        btnTabJangela = new Button();
        btnTabTerraza = new Button();
        btnTabBarra = new Button();
        btnTabVIP = new Button();
        btnTabGuztiak = new Button();
        pnlContent = new Panel();
        pnlMahaiak = new FlowLayoutPanel();
        pnlSectionHeader = new Panel();
        lblSummary = new Label();
        lblSectionTitle = new Label();
        pnlTopBar.SuspendLayout();
        tblTopBar.SuspendLayout();
        pnlBrandGroup.SuspendLayout();
        pnlProfile.SuspendLayout();
        tblServerInfo.SuspendLayout();
        pnlTabStrip.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlSectionHeader.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTopBar (Goiko barra zuria - TableLayoutPanel moldagarriarekin)
        // 
        pnlTopBar.BackColor = Color.White;
        pnlTopBar.Controls.Add(tblTopBar);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Location = new Point(0, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Padding = new Padding(20, 12, 20, 12);
        pnlTopBar.Size = new Size(1280, 82);
        pnlTopBar.TabIndex = 0;
        // 
        // tblTopBar
        // 
        tblTopBar.ColumnCount = 3;
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblTopBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblTopBar.Controls.Add(pnlBrandGroup, 0, 0);
        tblTopBar.Controls.Add(pnlProfile, 2, 0);
        tblTopBar.Dock = DockStyle.Fill;
        tblTopBar.Name = "tblTopBar";
        tblTopBar.RowCount = 1;
        tblTopBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblTopBar.TabIndex = 0;
        // 
        // pnlBrandGroup
        // 
        pnlBrandGroup.Anchor = AnchorStyles.Left;
        pnlBrandGroup.AutoSize = true;
        pnlBrandGroup.Controls.Add(lblLogo);
        pnlBrandGroup.Controls.Add(lblBrand);
        pnlBrandGroup.FlowDirection = FlowDirection.LeftToRight;
        pnlBrandGroup.Margin = new Padding(0);
        pnlBrandGroup.Name = "pnlBrandGroup";
        pnlBrandGroup.WrapContents = false;
        // 
        // lblLogo ("T1" txapa)
        // 
        lblLogo.BackColor = Color.FromArgb(136, 19, 55);
        lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Margin = new Padding(0, 2, 12, 2);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(50, 50);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "T1";
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblBrand ("T1 Jatetxea - Mahaiak")
        // 
        lblBrand.Anchor = AnchorStyles.Left;
        lblBrand.AutoSize = true;
        lblBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblBrand.ForeColor = Color.FromArgb(136, 19, 55);
        lblBrand.Margin = new Padding(0, 12, 8, 0);
        lblBrand.Name = "lblBrand";
        lblBrand.TabIndex = 1;
        lblBrand.Text = "T1 JATETXEA · MAHAIAK";
        lblBrand.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlProfile (Eskuineko erabiltzaile profila eta ekintzak - FlowLayoutPanel)
        // 
        pnlProfile.Anchor = AnchorStyles.Right;
        pnlProfile.AutoSize = true;
        pnlProfile.Controls.Add(lblAvatarCircle);
        pnlProfile.Controls.Add(tblServerInfo);
        pnlProfile.Controls.Add(btnErreserbak);
        pnlProfile.Controls.Add(btnFreskatu);
        pnlProfile.Controls.Add(btnLogout);
        pnlProfile.FlowDirection = FlowDirection.LeftToRight;
        pnlProfile.Margin = new Padding(0);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.TabIndex = 2;
        pnlProfile.WrapContents = false;
        // 
        // lblAvatarCircle (Profil borobila)
        // 
        lblAvatarCircle.BackColor = Color.FromArgb(239, 246, 255);
        lblAvatarCircle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblAvatarCircle.ForeColor = Color.FromArgb(37, 99, 235);
        lblAvatarCircle.Margin = new Padding(0, 4, 10, 4);
        lblAvatarCircle.Name = "lblAvatarCircle";
        lblAvatarCircle.Size = new Size(46, 46);
        lblAvatarCircle.TabIndex = 0;
        lblAvatarCircle.Text = "AG";
        lblAvatarCircle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // tblServerInfo
        // 
        tblServerInfo.Anchor = AnchorStyles.Left;
        tblServerInfo.AutoSize = true;
        tblServerInfo.ColumnCount = 1;
        tblServerInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblServerInfo.Controls.Add(lblServerName, 0, 0);
        tblServerInfo.Controls.Add(lblServerStatus, 0, 1);
        tblServerInfo.Margin = new Padding(0, 4, 14, 0);
        tblServerInfo.Name = "tblServerInfo";
        tblServerInfo.RowCount = 2;
        tblServerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblServerInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // lblServerName (Zerbitzariaren izena)
        // 
        lblServerName.AutoSize = true;
        lblServerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblServerName.ForeColor = Color.FromArgb(30, 41, 59);
        lblServerName.Margin = new Padding(0);
        lblServerName.Name = "lblServerName";
        lblServerName.TabIndex = 1;
        lblServerName.Text = "Ane G.";
        lblServerName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblServerStatus ("● Online")
        // 
        lblServerStatus.AutoSize = true;
        lblServerStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblServerStatus.ForeColor = Color.FromArgb(22, 163, 74);
        lblServerStatus.Margin = new Padding(0);
        lblServerStatus.Name = "lblServerStatus";
        lblServerStatus.TabIndex = 2;
        lblServerStatus.Text = "● Online";
        lblServerStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnErreserbak ("Erreserbak")
        // 
        btnErreserbak.BackColor = Color.FromArgb(245, 243, 255);
        btnErreserbak.Cursor = Cursors.Hand;
        btnErreserbak.FlatAppearance.BorderColor = Color.FromArgb(196, 181, 253);
        btnErreserbak.FlatStyle = FlatStyle.Flat;
        btnErreserbak.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnErreserbak.ForeColor = Color.FromArgb(109, 40, 217);
        btnErreserbak.Margin = new Padding(0, 6, 8, 6);
        btnErreserbak.Name = "btnErreserbak";
        btnErreserbak.Size = new Size(124, 42);
        btnErreserbak.TabIndex = 2;
        btnErreserbak.Text = "Erreserbak";
        btnErreserbak.UseVisualStyleBackColor = false;
        // 
        // btnFreskatu ("Freskatu")
        // 
        btnFreskatu.BackColor = Color.FromArgb(241, 245, 249);
        btnFreskatu.Cursor = Cursors.Hand;
        btnFreskatu.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnFreskatu.FlatStyle = FlatStyle.Flat;
        btnFreskatu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFreskatu.ForeColor = Color.FromArgb(51, 65, 85);
        btnFreskatu.Margin = new Padding(0, 6, 8, 6);
        btnFreskatu.Name = "btnFreskatu";
        btnFreskatu.Size = new Size(98, 42);
        btnFreskatu.TabIndex = 3;
        btnFreskatu.Text = "Freskatu";
        btnFreskatu.UseVisualStyleBackColor = false;
        // 
        // btnLogout ("Saioa Itxi")
        // 
        btnLogout.BackColor = Color.FromArgb(136, 19, 55);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Margin = new Padding(0, 6, 0, 6);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(110, 42);
        btnLogout.TabIndex = 4;
        btnLogout.Text = "Saioa Itxi";
        btnLogout.UseVisualStyleBackColor = false;
        // 
        // pnlTabStrip (Guneen fitxak: Jangela Nagusia, Terraza, Barra, VIP, Guztiak)
        // 
        pnlTabStrip.AutoScroll = true;
        pnlTabStrip.AutoSize = true;
        pnlTabStrip.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTabStrip.BackColor = Color.White;
        pnlTabStrip.Controls.Add(btnTabJangela);
        pnlTabStrip.Controls.Add(btnTabTerraza);
        pnlTabStrip.Controls.Add(btnTabBarra);
        pnlTabStrip.Controls.Add(btnTabVIP);
        pnlTabStrip.Controls.Add(btnTabGuztiak);
        pnlTabStrip.Dock = DockStyle.Top;
        pnlTabStrip.FlowDirection = FlowDirection.LeftToRight;
        pnlTabStrip.Location = new Point(0, 82);
        pnlTabStrip.MinimumSize = new Size(0, 64);
        pnlTabStrip.Name = "pnlTabStrip";
        pnlTabStrip.Padding = new Padding(24, 10, 24, 10);
        pnlTabStrip.Size = new Size(1280, 64);
        pnlTabStrip.TabIndex = 1;
        pnlTabStrip.WrapContents = false;
        // 
        // btnTabJangela
        // 
        btnTabJangela.AutoSize = true;
        btnTabJangela.BackColor = Color.White;
        btnTabJangela.Cursor = Cursors.Hand;
        btnTabJangela.FlatAppearance.BorderSize = 0;
        btnTabJangela.FlatStyle = FlatStyle.Flat;
        btnTabJangela.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnTabJangela.ForeColor = Color.FromArgb(136, 19, 55);
        btnTabJangela.Margin = new Padding(0, 0, 10, 0);
        btnTabJangela.MinimumSize = new Size(0, 38);
        btnTabJangela.Name = "btnTabJangela";
        btnTabJangela.Padding = new Padding(18, 6, 18, 6);
        btnTabJangela.TabIndex = 0;
        btnTabJangela.Text = "Jangela Nagusia";
        btnTabJangela.UseVisualStyleBackColor = false;
        // 
        // btnTabTerraza
        // 
        btnTabTerraza.AutoSize = true;
        btnTabTerraza.BackColor = Color.White;
        btnTabTerraza.Cursor = Cursors.Hand;
        btnTabTerraza.FlatAppearance.BorderSize = 0;
        btnTabTerraza.FlatStyle = FlatStyle.Flat;
        btnTabTerraza.Font = new Font("Segoe UI", 11F);
        btnTabTerraza.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabTerraza.Margin = new Padding(0, 0, 10, 0);
        btnTabTerraza.MinimumSize = new Size(0, 38);
        btnTabTerraza.Name = "btnTabTerraza";
        btnTabTerraza.Padding = new Padding(18, 6, 18, 6);
        btnTabTerraza.TabIndex = 1;
        btnTabTerraza.Text = "Terraza";
        btnTabTerraza.UseVisualStyleBackColor = false;
        // 
        // btnTabBarra
        // 
        btnTabBarra.AutoSize = true;
        btnTabBarra.BackColor = Color.White;
        btnTabBarra.Cursor = Cursors.Hand;
        btnTabBarra.FlatAppearance.BorderSize = 0;
        btnTabBarra.FlatStyle = FlatStyle.Flat;
        btnTabBarra.Font = new Font("Segoe UI", 11F);
        btnTabBarra.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabBarra.Margin = new Padding(0, 0, 10, 0);
        btnTabBarra.MinimumSize = new Size(0, 38);
        btnTabBarra.Name = "btnTabBarra";
        btnTabBarra.Padding = new Padding(18, 6, 18, 6);
        btnTabBarra.TabIndex = 2;
        btnTabBarra.Text = "Barra";
        btnTabBarra.UseVisualStyleBackColor = false;
        // 
        // btnTabVIP
        // 
        btnTabVIP.AutoSize = true;
        btnTabVIP.BackColor = Color.White;
        btnTabVIP.Cursor = Cursors.Hand;
        btnTabVIP.FlatAppearance.BorderSize = 0;
        btnTabVIP.FlatStyle = FlatStyle.Flat;
        btnTabVIP.Font = new Font("Segoe UI", 11F);
        btnTabVIP.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabVIP.Margin = new Padding(0, 0, 10, 0);
        btnTabVIP.MinimumSize = new Size(0, 38);
        btnTabVIP.Name = "btnTabVIP";
        btnTabVIP.Padding = new Padding(18, 6, 18, 6);
        btnTabVIP.TabIndex = 3;
        btnTabVIP.Text = "VIP";
        btnTabVIP.UseVisualStyleBackColor = false;
        // 
        // btnTabGuztiak
        // 
        btnTabGuztiak.AutoSize = true;
        btnTabGuztiak.BackColor = Color.White;
        btnTabGuztiak.Cursor = Cursors.Hand;
        btnTabGuztiak.FlatAppearance.BorderSize = 0;
        btnTabGuztiak.FlatStyle = FlatStyle.Flat;
        btnTabGuztiak.Font = new Font("Segoe UI", 11F);
        btnTabGuztiak.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabGuztiak.Margin = new Padding(0, 0, 10, 0);
        btnTabGuztiak.MinimumSize = new Size(0, 38);
        btnTabGuztiak.Name = "btnTabGuztiak";
        btnTabGuztiak.Padding = new Padding(18, 6, 18, 6);
        btnTabGuztiak.TabIndex = 4;
        btnTabGuztiak.Text = "Guztiak";
        btnTabGuztiak.UseVisualStyleBackColor = false;
        // 
        // pnlContent (Erdiko edukia)
        // 
        pnlContent.BackColor = Color.FromArgb(241, 245, 249);
        pnlContent.Controls.Add(pnlMahaiak);
        pnlContent.Controls.Add(pnlSectionHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 140);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24, 14, 24, 18);
        pnlContent.Size = new Size(1280, 660);
        pnlContent.TabIndex = 2;
        // 
        // pnlSectionHeader (Sekzioaren goiburua eta laburpena)
        // 
        pnlSectionHeader.Controls.Add(lblSummary);
        pnlSectionHeader.Controls.Add(lblSectionTitle);
        pnlSectionHeader.Dock = DockStyle.Top;
        pnlSectionHeader.Location = new Point(24, 14);
        pnlSectionHeader.Name = "pnlSectionHeader";
        pnlSectionHeader.Size = new Size(1232, 50);
        pnlSectionHeader.TabIndex = 0;
        // 
        // lblSectionTitle ("JANGELA NAGUSIA")
        // 
        lblSectionTitle.AutoSize = true;
        lblSectionTitle.Dock = DockStyle.Left;
        lblSectionTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
        lblSectionTitle.ForeColor = Color.FromArgb(30, 41, 59);
        lblSectionTitle.Name = "lblSectionTitle";
        lblSectionTitle.TabIndex = 0;
        lblSectionTitle.Text = "JANGELA NAGUSIA";
        lblSectionTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblSummary (Mahaien egoera laburpena)
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 10F);
        lblSummary.ForeColor = Color.FromArgb(100, 116, 139);
        lblSummary.Name = "lblSummary";
        lblSummary.TabIndex = 1;
        lblSummary.Text = "Guztira: 6  |  Libre: 5  |  Okupatuta: 0  |  Bidean: 0  |  Garbitzen: 1";
        lblSummary.TextAlign = ContentAlignment.MiddleRight;
        // 
        // pnlMahaiak (Mahai txartelen sareta dinamikoa)
        // 
        pnlMahaiak.AutoScroll = true;
        pnlMahaiak.Dock = DockStyle.Fill;
        pnlMahaiak.Name = "pnlMahaiak";
        pnlMahaiak.Padding = new Padding(0, 10, 0, 10);
        pnlMahaiak.TabIndex = 1;
        // 
        // MahaiakForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1280, 800);
        Controls.Add(pnlContent);
        Controls.Add(pnlTabStrip);
        Controls.Add(pnlTopBar);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimizeBox = true;
        MinimumSize = new Size(900, 600);
        Name = "MahaiakForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "T1 Jatetxea - Mahaiak";
        WindowState = FormWindowState.Maximized;
        pnlTopBar.ResumeLayout(false);
        tblTopBar.ResumeLayout(false);
        tblTopBar.PerformLayout();
        pnlBrandGroup.ResumeLayout(false);
        pnlBrandGroup.PerformLayout();
        pnlProfile.ResumeLayout(false);
        pnlProfile.PerformLayout();
        tblServerInfo.ResumeLayout(false);
        tblServerInfo.PerformLayout();
        pnlTabStrip.ResumeLayout(false);
        pnlTabStrip.PerformLayout();
        pnlContent.ResumeLayout(false);
        pnlSectionHeader.ResumeLayout(false);
        pnlSectionHeader.PerformLayout();
        ResumeLayout(false);
    }

    private Panel pnlTopBar;
    private TableLayoutPanel tblTopBar;
    private FlowLayoutPanel pnlBrandGroup;
    private Label lblLogo;
    private Label lblBrand;
    private FlowLayoutPanel pnlProfile;
    private Label lblAvatarCircle;
    private TableLayoutPanel tblServerInfo;
    private Label lblServerName;
    private Label lblServerStatus;
    private Button btnErreserbak;
    private Button btnFreskatu;
    private Button btnLogout;
    private FlowLayoutPanel pnlTabStrip;
    private Button btnTabJangela;
    private Button btnTabTerraza;
    private Button btnTabBarra;
    private Button btnTabVIP;
    private Button btnTabGuztiak;
    private Panel pnlContent;
    private Panel pnlSectionHeader;
    private Label lblSectionTitle;
    private Label lblSummary;
    private FlowLayoutPanel pnlMahaiak;
}
