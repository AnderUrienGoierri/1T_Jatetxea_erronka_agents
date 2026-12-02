using Jatetxea.Desktop.Models;
using Jatetxea.Desktop.Services;
using Jatetxea.Desktop.UI;

namespace Jatetxea.Desktop.Forms;

/// <summary>
/// TPV Barne-Txat leihoa (BaseTpvForm oinarri-klasea heredatzen du).
/// Gerente aplikaziotik aktibatutako erabiltzaileek soilik bidali/irakur ditzakete mezuak.
/// </summary>
public sealed class TxataForm : BaseTpvForm
{
    private readonly LangileaDto _langilea;
    private readonly IApiService _api;
    private readonly System.Windows.Forms.Timer _refreshTimer;

    private readonly Panel _pnlTop;
    private readonly Label _lblTitle;
    private readonly Label _lblStatusBadge;
    private readonly ComboBox _cmbGela;
    private readonly Button _btnItxi;

    private readonly Panel _pnlCenter;
    private readonly RichTextBox _rtbMessages;
    private readonly Panel _pnlBottom;
    private readonly TextBox _txtMessage;
    private readonly Button _btnBidali;
    private readonly Label _lblInfo;

    private bool _kargatzen;
    private bool _txataBaimenduta = true;
    private int _azkenMezuId = -1;

    public TxataForm(LangileaDto langilea, IApiService api)
    {
        _langilea = langilea;
        _api = api;

        Text = $"T1 Jatetxea · Barne Txata ({_langilea.Izena})";
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.WarmLinen;

        // Goiko barra (Theme.S bidez DPI eta leiho-tamaina guztietara egokitua)
        _pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            BackColor = Theme.MarbleWhite
        };
        _pnlTop.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.WarmTaupe, 1.2f);
            e.Graphics.DrawLine(pen, 0, _pnlTop.Height - 1, _pnlTop.Width, _pnlTop.Height - 1);
        };

        _lblTitle = new Label
        {
            Text = "BARNE TXATA",
            Font = Theme.DisplayFont(14f),
            ForeColor = Theme.ChiantiPrimary,
            AutoSize = true
        };

        _lblStatusBadge = new Label
        {
            Text = "Egiaztatzen...",
            Font = Theme.BodyFont(9f, bold: true),
            ForeColor = Theme.Warning,
            BackColor = Theme.WarningBg,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = true
        };

        _cmbGela = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = Theme.BodyFont(9.5f, bold: true)
        };
        _cmbGela.Items.AddRange(new object[] { "Orokorra", "Jangela", "Sukaldea", "Barra" });
        _cmbGela.SelectedIndex = 0;
        _cmbGela.SelectedIndexChanged += async (_, _) =>
        {
            _azkenMezuId = -1;
            await KargatuMezuakAsync(isSilent: false);
        };

        _btnItxi = new Button
        {
            Text = "Itxi",
            AutoSize = false
        };
        Theme.StyleButton(_btnItxi, Theme.StoneMist, Theme.EspressoInk, Theme.WarmTaupe, radius: 10, fontSize: 9.5f);
        _btnItxi.Click += (_, _) => Close();

        _pnlTop.Controls.Add(_lblTitle);
        _pnlTop.Controls.Add(_lblStatusBadge);
        _pnlTop.Controls.Add(_cmbGela);
        _pnlTop.Controls.Add(_btnItxi);

        // Mezuen gunea
        _pnlCenter = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.WarmLinen
        };

        _rtbMessages = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Theme.MarbleWhite,
            ForeColor = Theme.EspressoInk,
            Font = Theme.BodyFont(10.5f, bold: false),
            DetectUrls = false
        };
        _pnlCenter.Controls.Add(_rtbMessages);

        // Beheko idazketa-barra
        _pnlBottom = new Panel
        {
            Dock = DockStyle.Bottom,
            BackColor = Theme.MarbleWhite
        };
        _pnlBottom.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.WarmTaupe, 1.2f);
            e.Graphics.DrawLine(pen, 0, 0, _pnlBottom.Width, 0);
        };

        _txtMessage = new TextBox
        {
            Font = Theme.BodyFont(10.5f, bold: false),
            PlaceholderText = "Idatzi mezua eta sakatu Enter edo Bidali..."
        };
        _txtMessage.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await BidaliMezuaAsync();
            }
        };

        _btnBidali = new Button
        {
            Text = "Bidali",
            AutoSize = false
        };
        Theme.StyleButton(_btnBidali, Theme.ChiantiPrimary, Theme.MarbleWhite, null, radius: 10, fontSize: 9.5f);
        _btnBidali.Click += async (_, _) => await BidaliMezuaAsync();

        _lblInfo = new Label
        {
            Text = "Mezuak kargatzen...",
            Font = Theme.BodyFont(8.5f, bold: false),
            ForeColor = Theme.WarmSlate,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _pnlBottom.Controls.Add(_txtMessage);
        _pnlBottom.Controls.Add(_btnBidali);
        _pnlBottom.Controls.Add(_lblInfo);

        Controls.Add(_pnlCenter);
        Controls.Add(_pnlBottom);
        Controls.Add(_pnlTop);

        AplikatuGaiKomuna();
        ClientSize = new Size(Theme.S(this, 960), Theme.S(this, 660));
        AktibatuDpiEgokitzapena(640, 480);

        _refreshTimer = new System.Windows.Forms.Timer { Interval = 2000 };
        _refreshTimer.Tick += async (_, _) => await KargatuMezuakAsync(isSilent: true);

        Resize += (_, _) => EgokituResponsiveDiseinua();
        Load += async (_, _) =>
        {
            EgokituResponsiveDiseinua();
            await KargatuMezuakAsync(isSilent: false);
            _refreshTimer.Start();
        };

        FormClosed += (_, _) =>
        {
            _refreshTimer.Stop();
            _refreshTimer.Dispose();
        };
    }

    public override void EgokituDpiAldaketan()
    {
        EgokituResponsiveDiseinua();
    }

    private void EgokituResponsiveDiseinua()
    {
        int S(int px) => Theme.S(this, px);
        int padX = S(18);
        int gap = S(12);

        // 1. Goiko barra: DPI-rekin eskalatutako botoiak eta gainjarpenik gabeko itzulbiratzea
        _lblStatusBadge.Padding = new Padding(S(10), S(5), S(10), S(5));
        _btnItxi.Size = new Size(S(92), S(40));
        _cmbGela.Width = S(155);

        int wTop = Math.Max(S(400), _pnlTop.ClientSize.Width);
        int itxiX = wTop - padX - _btnItxi.Width;
        int cmbX = itxiX - gap - _cmbGela.Width;
        int badgeRightNeeded = padX + _lblTitle.PreferredWidth + S(14) + _lblStatusBadge.PreferredWidth + S(16);
        bool biLerro = badgeRightNeeded > cmbX;

        if (!biLerro)
        {
            _pnlTop.Height = S(74);
            int yMid = _pnlTop.Height / 2;
            _lblTitle.Location = new Point(padX, yMid - (_lblTitle.Height / 2));
            _lblStatusBadge.Location = new Point(_lblTitle.Right + S(14), yMid - (_lblStatusBadge.Height / 2));
            _btnItxi.Location = new Point(itxiX, yMid - (_btnItxi.Height / 2));
            _cmbGela.Location = new Point(cmbX, yMid - (_cmbGela.Height / 2));
        }
        else
        {
            _pnlTop.Height = S(116);
            int yRow1 = S(14);
            _lblTitle.Location = new Point(padX, yRow1);
            _lblStatusBadge.Location = new Point(_lblTitle.Right + S(12), yRow1 + ((_lblTitle.Height - _lblStatusBadge.Height) / 2));
            int yRow2 = S(62);
            _btnItxi.Location = new Point(itxiX, yRow2);
            _cmbGela.Location = new Point(cmbX, yRow2 + ((_btnItxi.Height - _cmbGela.Height) / 2));
        }

        // 2. Erdiko mezu-gunea
        _pnlCenter.Padding = new Padding(padX, S(14), padX, S(14));

        // 3. Beheko barra
        int btnW = S(116);
        int btnH = S(40);
        _btnBidali.Size = new Size(btnW, btnH);
        _pnlBottom.Height = S(104);

        int wBot = Math.Max(S(400), _pnlBottom.ClientSize.Width);
        int bidaliX = wBot - padX - btnW;
        int yInputRow = S(14);
        _btnBidali.Location = new Point(bidaliX, yInputRow);
        _txtMessage.Location = new Point(padX, yInputRow + ((btnH - _txtMessage.Height) / 2));
        _txtMessage.Width = Math.Max(S(180), bidaliX - padX - gap);

        _lblInfo.Location = new Point(padX, yInputRow + btnH + S(8));
        _lblInfo.Size = new Size(Math.Max(S(200), wBot - (padX * 2)), S(26));
    }

    private async Task KargatuMezuakAsync(bool isSilent)
    {
        if (_kargatzen || IsDisposed) return;
        _kargatzen = true;

        try
        {
            string gela = _cmbGela.SelectedItem?.ToString() ?? "Orokorra";
            var (okEgoera, msgEgoera, egoera) = await _api.GetTxatEgoeraAsync(_langilea.Id);
            if (IsDisposed) return;

            if (!okEgoera || egoera == null || !egoera.Baimenduta)
            {
                _txataBaimenduta = false;
                EguneratuTxatEgoeraUi(false, egoera != null && !egoera.TxataAktibo
                    ? "Txata DESAKTIBATUTA daukazu. Kudeatzaileak aktibatu behar dizu."
                    : (string.IsNullOrWhiteSpace(msgEgoera) ? "Txata ez dago baimenduta." : msgEgoera));
                return;
            }

            _txataBaimenduta = true;
            var (ok, mezua, mezuak) = await _api.GetTxatMezuakAsync(gela, _langilea.Id);
            if (IsDisposed) return;

            if (!ok)
            {
                _txataBaimenduta = false;
                EguneratuTxatEgoeraUi(false, mezua);
                return;
            }

            EguneratuTxatEgoeraUi(true, $"{mezuak.Count} mezu '{gela}' gelan · Sinkronizatuta ({DateTime.Now:HH:mm:ss})");

            int azkenId = mezuak.Count > 0 ? mezuak[^1].Id : 0;
            if (!isSilent || azkenId != _azkenMezuId)
            {
                _azkenMezuId = azkenId;
                MarraztuMezuak(mezuak);
            }
        }
        finally
        {
            _kargatzen = false;
        }
    }

    private void EguneratuTxatEgoeraUi(bool baimenduta, string info)
    {
        _txtMessage.Enabled = baimenduta;
        _btnBidali.Enabled = baimenduta;

        if (baimenduta)
        {
            _lblStatusBadge.Text = "● Txata AKTIBATUTA";
            _lblStatusBadge.ForeColor = Theme.Success;
            _lblStatusBadge.BackColor = Theme.SuccessBg;
            _lblInfo.ForeColor = Theme.WarmSlate;
        }
        else
        {
            _lblStatusBadge.Text = "✕ Txata DESAKTIBATUTA";
            _lblStatusBadge.ForeColor = Theme.Danger;
            _lblStatusBadge.BackColor = Theme.DangerBg;
            _lblInfo.ForeColor = Theme.Danger;
            _rtbMessages.Clear();
            _rtbMessages.SelectionColor = Theme.Danger;
            _rtbMessages.SelectionFont = Theme.BodyFont(11f, bold: true);
            _rtbMessages.AppendText("\n  " + info + "\n");
        }

        _lblInfo.Text = info;
    }

    private void MarraztuMezuak(List<TxatMezuaDto> mezuak)
    {
        _rtbMessages.Clear();
        if (mezuak.Count == 0)
        {
            _rtbMessages.SelectionColor = Theme.StoneMuted;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: false);
            _rtbMessages.AppendText("Oraindik ez dago mezurik gela honetan. Idatzi lehen mezua!\n");
            return;
        }

        foreach (var m in mezuak)
        {
            string ordua = m.SortzeData.Length >= 16 ? m.SortzeData.Substring(11, 5) : m.SortzeData;
            bool nirea = m.LangileaId == _langilea.Id;

            _rtbMessages.SelectionColor = Theme.StoneMuted;
            _rtbMessages.SelectionFont = Theme.MonoFont(9f, bold: false);
            _rtbMessages.AppendText($"[{ordua}] ");

            _rtbMessages.SelectionColor = nirea ? Theme.ChiantiPrimary : Theme.Info;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: true);
            _rtbMessages.AppendText($"{m.LangileIzena} ({m.Rola}): ");

            _rtbMessages.SelectionColor = Theme.EspressoInk;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: false);
            _rtbMessages.AppendText(m.Testua + "\n");
        }

        _rtbMessages.SelectionStart = _rtbMessages.TextLength;
        _rtbMessages.ScrollToCaret();
    }

    private async Task BidaliMezuaAsync()
    {
        if (!_txataBaimenduta) return;
        string testua = _txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(testua)) return;

        string gela = _cmbGela.SelectedItem?.ToString() ?? "Orokorra";
        _btnBidali.Enabled = false;
        _lblInfo.Text = "Mezua bidaltzen...";

        var (ok, mezua) = await _api.BidaliTxatMezuaAsync(_langilea.Id, gela, testua);
        if (IsDisposed) return;

        _btnBidali.Enabled = _txataBaimenduta;
        if (ok)
        {
            _txtMessage.Clear();
            _azkenMezuId = -1;
            await KargatuMezuakAsync(isSilent: false);
            _txtMessage.Focus();
        }
        else
        {
            _lblInfo.ForeColor = Theme.Danger;
            _lblInfo.Text = mezua;
            await KargatuMezuakAsync(isSilent: false);
        }
    }
}
