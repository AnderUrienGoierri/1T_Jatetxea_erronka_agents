namespace Jatetxea.Desktop.Forms;

partial class ErreserbaBerriaModal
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
        pnlHeader = new Panel();
        tblHeader = new TableLayoutPanel();
        lblTit = new Label();
        lblSub = new Label();
        pnlFooter = new Panel();
        flowFooter = new FlowLayoutPanel();
        _btnGorde = new Button();
        _btnUtzi = new Button();
        pnlBody = new Panel();
        tblForm = new TableLayoutPanel();
        lblIzena = new Label();
        lblAbizena = new Label();
        _txtIzena = new TextBox();
        _txtAbizena = new TextBox();
        lblTel = new Label();
        lblMail = new Label();
        _txtTelefonoa = new TextBox();
        _txtEmaila = new TextBox();
        lblData = new Label();
        lblTxanda = new Label();
        _dtpData = new DateTimePicker();
        _cmbTxanda = new ComboBox();
        lblPax = new Label();
        lblMahaia = new Label();
        _nudPax = new NumericUpDown();
        _cmbMahaia = new ComboBox();
        lblJatorria = new Label();
        _cmbJatorria = new ComboBox();
        lblOharrak = new Label();
        _txtOharrak = new TextBox();
        _lblErrorea = new Label();
        pnlHeader.SuspendLayout();
        tblHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        flowFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        tblForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_nudPax).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(136, 19, 55);
        pnlHeader.Controls.Add(tblHeader);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(24, 12, 24, 12);
        pnlHeader.Size = new Size(760, 82);
        pnlHeader.TabIndex = 2;
        // 
        // tblHeader
        // 
        tblHeader.ColumnCount = 1;
        tblHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblHeader.Controls.Add(lblTit, 0, 0);
        tblHeader.Controls.Add(lblSub, 0, 1);
        tblHeader.Dock = DockStyle.Fill;
        tblHeader.Location = new Point(24, 12);
        tblHeader.Name = "tblHeader";
        tblHeader.RowCount = 2;
        tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tblHeader.Size = new Size(712, 58);
        tblHeader.TabIndex = 0;
        // 
        // lblTit
        // 
        lblTit.Dock = DockStyle.Fill;
        lblTit.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
        lblTit.ForeColor = Color.White;
        lblTit.Location = new Point(3, 0);
        lblTit.Name = "lblTit";
        lblTit.Size = new Size(706, 31);
        lblTit.TabIndex = 0;
        lblTit.Text = "Erreserba Berria Sartu";
        lblTit.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblSub
        // 
        lblSub.Dock = DockStyle.Fill;
        lblSub.Font = new Font("Segoe UI", 9.2F);
        lblSub.ForeColor = Color.FromArgb(254, 205, 211);
        lblSub.Location = new Point(3, 31);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(706, 27);
        lblSub.TabIndex = 1;
        lblSub.Text = "Telefonoz edo Pertsonan jasota";
        lblSub.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.White;
        pnlFooter.Controls.Add(flowFooter);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 548);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(24, 14, 24, 14);
        pnlFooter.Size = new Size(760, 72);
        pnlFooter.TabIndex = 1;
        // 
        // flowFooter
        // 
        flowFooter.Controls.Add(_btnGorde);
        flowFooter.Controls.Add(_btnUtzi);
        flowFooter.Dock = DockStyle.Fill;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Location = new Point(24, 14);
        flowFooter.Name = "flowFooter";
        flowFooter.Size = new Size(712, 44);
        flowFooter.TabIndex = 0;
        flowFooter.WrapContents = false;
        // 
        // _btnGorde
        // 
        _btnGorde.BackColor = Color.FromArgb(136, 19, 55);
        _btnGorde.Cursor = Cursors.Hand;
        _btnGorde.FlatAppearance.BorderSize = 0;
        _btnGorde.FlatStyle = FlatStyle.Flat;
        _btnGorde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnGorde.ForeColor = Color.White;
        _btnGorde.Location = new Point(526, 0);
        _btnGorde.Margin = new Padding(12, 0, 0, 0);
        _btnGorde.Name = "_btnGorde";
        _btnGorde.Size = new Size(186, 42);
        _btnGorde.TabIndex = 1;
        _btnGorde.Text = "Gorde Erreserba";
        _btnGorde.UseVisualStyleBackColor = false;
        // 
        // _btnUtzi
        // 
        _btnUtzi.BackColor = Color.FromArgb(241, 245, 249);
        _btnUtzi.Cursor = Cursors.Hand;
        _btnUtzi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        _btnUtzi.FlatStyle = FlatStyle.Flat;
        _btnUtzi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _btnUtzi.ForeColor = Color.FromArgb(71, 85, 105);
        _btnUtzi.Location = new Point(402, 0);
        _btnUtzi.Margin = new Padding(0);
        _btnUtzi.Name = "_btnUtzi";
        _btnUtzi.Size = new Size(112, 42);
        _btnUtzi.TabIndex = 0;
        _btnUtzi.Text = "Utzi";
        _btnUtzi.UseVisualStyleBackColor = false;
        // 
        // pnlBody
        // 
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = Color.FromArgb(248, 250, 252);
        pnlBody.Controls.Add(tblForm);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 82);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(24, 16, 24, 12);
        pnlBody.Size = new Size(760, 466);
        pnlBody.TabIndex = 0;
        // 
        // tblForm
        // 
        tblForm.ColumnCount = 2;
        tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblForm.Controls.Add(lblIzena, 0, 0);
        tblForm.Controls.Add(lblAbizena, 1, 0);
        tblForm.Controls.Add(_txtIzena, 0, 1);
        tblForm.Controls.Add(_txtAbizena, 1, 1);
        tblForm.Controls.Add(lblTel, 0, 2);
        tblForm.Controls.Add(lblMail, 1, 2);
        tblForm.Controls.Add(_txtTelefonoa, 0, 3);
        tblForm.Controls.Add(_txtEmaila, 1, 3);
        tblForm.Controls.Add(lblData, 0, 4);
        tblForm.Controls.Add(lblTxanda, 1, 4);
        tblForm.Controls.Add(_dtpData, 0, 5);
        tblForm.Controls.Add(_cmbTxanda, 1, 5);
        tblForm.Controls.Add(lblPax, 0, 6);
        tblForm.Controls.Add(lblMahaia, 1, 6);
        tblForm.Controls.Add(_nudPax, 0, 7);
        tblForm.Controls.Add(_cmbMahaia, 1, 7);
        tblForm.Controls.Add(lblJatorria, 0, 8);
        tblForm.Controls.Add(_cmbJatorria, 0, 9);
        tblForm.Controls.Add(lblOharrak, 0, 10);
        tblForm.Controls.Add(_txtOharrak, 0, 11);
        tblForm.Controls.Add(_lblErrorea, 0, 12);
        tblForm.Dock = DockStyle.Fill;
        tblForm.Location = new Point(24, 16);
        tblForm.Name = "tblForm";
        tblForm.RowCount = 13;
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblForm.RowStyles.Add(new RowStyle());
        tblForm.Size = new Size(712, 438);
        tblForm.TabIndex = 0;
        // 
        // lblIzena
        // 
        lblIzena.AutoSize = true;
        lblIzena.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIzena.ForeColor = Color.FromArgb(51, 65, 85);
        lblIzena.Location = new Point(0, 0);
        lblIzena.Margin = new Padding(0, 0, 10, 4);
        lblIzena.Name = "lblIzena";
        lblIzena.Size = new Size(254, 32);
        lblIzena.TabIndex = 0;
        lblIzena.Text = "Bezeroaren Izena (*):";
        // 
        // lblAbizena
        // 
        lblAbizena.AutoSize = true;
        lblAbizena.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAbizena.ForeColor = Color.FromArgb(51, 65, 85);
        lblAbizena.Location = new Point(366, 0);
        lblAbizena.Margin = new Padding(10, 0, 0, 4);
        lblAbizena.Name = "lblAbizena";
        lblAbizena.Size = new Size(113, 32);
        lblAbizena.TabIndex = 1;
        lblAbizena.Text = "Abizena:";
        // 
        // _txtIzena
        // 
        _txtIzena.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtIzena.Font = new Font("Segoe UI", 10F);
        _txtIzena.Location = new Point(0, 36);
        _txtIzena.Margin = new Padding(0, 0, 10, 12);
        _txtIzena.Name = "_txtIzena";
        _txtIzena.Size = new Size(346, 43);
        _txtIzena.TabIndex = 2;
        // 
        // _txtAbizena
        // 
        _txtAbizena.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtAbizena.Font = new Font("Segoe UI", 10F);
        _txtAbizena.Location = new Point(366, 36);
        _txtAbizena.Margin = new Padding(10, 0, 0, 12);
        _txtAbizena.Name = "_txtAbizena";
        _txtAbizena.Size = new Size(346, 43);
        _txtAbizena.TabIndex = 3;
        // 
        // lblTel
        // 
        lblTel.AutoSize = true;
        lblTel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTel.ForeColor = Color.FromArgb(51, 65, 85);
        lblTel.Location = new Point(0, 91);
        lblTel.Margin = new Padding(0, 0, 10, 4);
        lblTel.Name = "lblTel";
        lblTel.Size = new Size(169, 32);
        lblTel.TabIndex = 4;
        lblTel.Text = "Telefonoa (*):";
        // 
        // lblMail
        // 
        lblMail.AutoSize = true;
        lblMail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMail.ForeColor = Color.FromArgb(51, 65, 85);
        lblMail.Location = new Point(366, 91);
        lblMail.Margin = new Padding(10, 0, 0, 4);
        lblMail.Name = "lblMail";
        lblMail.Size = new Size(238, 32);
        lblMail.TabIndex = 5;
        lblMail.Text = "Emaila (hautazkoa):";
        // 
        // _txtTelefonoa
        // 
        _txtTelefonoa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtTelefonoa.Font = new Font("Segoe UI", 10F);
        _txtTelefonoa.Location = new Point(0, 127);
        _txtTelefonoa.Margin = new Padding(0, 0, 10, 12);
        _txtTelefonoa.Name = "_txtTelefonoa";
        _txtTelefonoa.Size = new Size(346, 43);
        _txtTelefonoa.TabIndex = 6;
        // 
        // _txtEmaila
        // 
        _txtEmaila.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _txtEmaila.Font = new Font("Segoe UI", 10F);
        _txtEmaila.Location = new Point(366, 127);
        _txtEmaila.Margin = new Padding(10, 0, 0, 12);
        _txtEmaila.Name = "_txtEmaila";
        _txtEmaila.Size = new Size(346, 43);
        _txtEmaila.TabIndex = 7;
        // 
        // lblData
        // 
        lblData.AutoSize = true;
        lblData.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblData.ForeColor = Color.FromArgb(51, 65, 85);
        lblData.Location = new Point(0, 182);
        lblData.Margin = new Padding(0, 0, 10, 4);
        lblData.Name = "lblData";
        lblData.Size = new Size(263, 32);
        lblData.TabIndex = 8;
        lblData.Text = "Erreserbaren Data (*):";
        // 
        // lblTxanda
        // 
        lblTxanda.AutoSize = true;
        lblTxanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTxanda.ForeColor = Color.FromArgb(51, 65, 85);
        lblTxanda.Location = new Point(366, 182);
        lblTxanda.Margin = new Padding(10, 0, 0, 4);
        lblTxanda.Name = "lblTxanda";
        lblTxanda.Size = new Size(138, 32);
        lblTxanda.TabIndex = 9;
        lblTxanda.Text = "Txanda (*):";
        // 
        // _dtpData
        // 
        _dtpData.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _dtpData.Font = new Font("Segoe UI", 10F);
        _dtpData.Format = DateTimePickerFormat.Short;
        _dtpData.Location = new Point(0, 218);
        _dtpData.Margin = new Padding(0, 0, 10, 12);
        _dtpData.Name = "_dtpData";
        _dtpData.Size = new Size(346, 43);
        _dtpData.TabIndex = 10;
        // 
        // _cmbTxanda
        // 
        _cmbTxanda.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _cmbTxanda.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTxanda.Font = new Font("Segoe UI", 10F);
        _cmbTxanda.FormattingEnabled = true;
        _cmbTxanda.Location = new Point(366, 219);
        _cmbTxanda.Margin = new Padding(10, 0, 0, 12);
        _cmbTxanda.Name = "_cmbTxanda";
        _cmbTxanda.Size = new Size(346, 45);
        _cmbTxanda.TabIndex = 11;
        // 
        // lblPax
        // 
        lblPax.AutoSize = true;
        lblPax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPax.ForeColor = Color.FromArgb(51, 65, 85);
        lblPax.Location = new Point(0, 273);
        lblPax.Margin = new Padding(0, 0, 10, 4);
        lblPax.Name = "lblPax";
        lblPax.Size = new Size(293, 32);
        lblPax.TabIndex = 12;
        lblPax.Text = "Pertsona Kopurua (Pax):";
        // 
        // lblMahaia
        // 
        lblMahaia.AutoSize = true;
        lblMahaia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMahaia.ForeColor = Color.FromArgb(51, 65, 85);
        lblMahaia.Location = new Point(366, 273);
        lblMahaia.Margin = new Padding(10, 0, 0, 4);
        lblMahaia.Name = "lblMahaia";
        lblMahaia.Size = new Size(236, 32);
        lblMahaia.TabIndex = 13;
        lblMahaia.Text = "Esleitutako Mahaia:";
        // 
        // _nudPax
        // 
        _nudPax.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _nudPax.Font = new Font("Segoe UI", 10F);
        _nudPax.Location = new Point(0, 309);
        _nudPax.Margin = new Padding(0, 0, 10, 12);
        _nudPax.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        _nudPax.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _nudPax.Name = "_nudPax";
        _nudPax.Size = new Size(346, 43);
        _nudPax.TabIndex = 14;
        _nudPax.Value = new decimal(new int[] { 2, 0, 0, 0 });
        // 
        // _cmbMahaia
        // 
        _cmbMahaia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _cmbMahaia.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbMahaia.Font = new Font("Segoe UI", 10F);
        _cmbMahaia.FormattingEnabled = true;
        _cmbMahaia.Location = new Point(366, 310);
        _cmbMahaia.Margin = new Padding(10, 0, 0, 12);
        _cmbMahaia.Name = "_cmbMahaia";
        _cmbMahaia.Size = new Size(346, 45);
        _cmbMahaia.TabIndex = 15;
        // 
        // lblJatorria
        // 
        lblJatorria.AutoSize = true;
        tblForm.SetColumnSpan(lblJatorria, 2);
        lblJatorria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblJatorria.ForeColor = Color.FromArgb(51, 65, 85);
        lblJatorria.Location = new Point(0, 364);
        lblJatorria.Margin = new Padding(0, 0, 0, 4);
        lblJatorria.Name = "lblJatorria";
        lblJatorria.Size = new Size(262, 32);
        lblJatorria.TabIndex = 16;
        lblJatorria.Text = "Erreserbaren Jatorria:";
        // 
        // _cmbJatorria
        // 
        _cmbJatorria.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tblForm.SetColumnSpan(_cmbJatorria, 2);
        _cmbJatorria.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbJatorria.Font = new Font("Segoe UI", 10F);
        _cmbJatorria.FormattingEnabled = true;
        _cmbJatorria.Location = new Point(0, 400);
        _cmbJatorria.Margin = new Padding(0, 0, 0, 12);
        _cmbJatorria.Name = "_cmbJatorria";
        _cmbJatorria.Size = new Size(712, 45);
        _cmbJatorria.TabIndex = 17;
        // 
        // lblOharrak
        // 
        lblOharrak.AutoSize = true;
        tblForm.SetColumnSpan(lblOharrak, 2);
        lblOharrak.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOharrak.ForeColor = Color.FromArgb(51, 65, 85);
        lblOharrak.Location = new Point(0, 452);
        lblOharrak.Margin = new Padding(0, 0, 0, 4);
        lblOharrak.Name = "lblOharrak";
        lblOharrak.Size = new Size(447, 32);
        lblOharrak.TabIndex = 18;
        lblOharrak.Text = "Oharrak / Alergiak / Eskaera Bereziak:";
        // 
        // _txtOharrak
        // 
        tblForm.SetColumnSpan(_txtOharrak, 2);
        _txtOharrak.Dock = DockStyle.Fill;
        _txtOharrak.Font = new Font("Segoe UI", 10F);
        _txtOharrak.Location = new Point(0, 488);
        _txtOharrak.Margin = new Padding(0, 0, 0, 8);
        _txtOharrak.Multiline = true;
        _txtOharrak.Name = "_txtOharrak";
        _txtOharrak.ScrollBars = ScrollBars.Vertical;
        _txtOharrak.Size = new Size(712, 1);
        _txtOharrak.TabIndex = 19;
        // 
        // _lblErrorea
        // 
        _lblErrorea.AutoSize = true;
        tblForm.SetColumnSpan(_lblErrorea, 2);
        _lblErrorea.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblErrorea.ForeColor = Color.FromArgb(220, 38, 38);
        _lblErrorea.Location = new Point(0, 402);
        _lblErrorea.Margin = new Padding(0);
        _lblErrorea.Name = "_lblErrorea";
        _lblErrorea.Size = new Size(0, 36);
        _lblErrorea.TabIndex = 20;
        // 
        // ErreserbaBerriaModal
        // 
        AcceptButton = _btnGorde;
        AutoScaleDimensions = new SizeF(192F, 192F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(248, 250, 252);
        CancelButton = _btnUtzi;
        ClientSize = new Size(760, 620);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(640, 540);
        Name = "ErreserbaBerriaModal";
        StartPosition = FormStartPosition.CenterParent;
        Text = "T1 Jatetxea - Erreserba Berria Sartu";
        pnlHeader.ResumeLayout(false);
        tblHeader.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        tblForm.ResumeLayout(false);
        tblForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)_nudPax).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private TableLayoutPanel tblHeader;
    private Label lblTit;
    private Label lblSub;
    private Panel pnlFooter;
    private FlowLayoutPanel flowFooter;
    private Button _btnUtzi;
    private Button _btnGorde;
    private Panel pnlBody;
    private TableLayoutPanel tblForm;
    private Label _lblErrorea;
    private TextBox _txtOharrak;
    private Label lblOharrak;
    private ComboBox _cmbJatorria;
    private Label lblJatorria;
    private ComboBox _cmbMahaia;
    private NumericUpDown _nudPax;
    private Label lblMahaia;
    private Label lblPax;
    private ComboBox _cmbTxanda;
    private DateTimePicker _dtpData;
    private Label lblTxanda;
    private Label lblData;
    private TextBox _txtEmaila;
    private TextBox _txtTelefonoa;
    private Label lblMail;
    private Label lblTel;
    private TextBox _txtAbizena;
    private TextBox _txtIzena;
    private Label lblAbizena;
    private Label lblIzena;
}
