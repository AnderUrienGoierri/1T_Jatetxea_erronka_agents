using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Jatetxea.Desktop.Models;
using Jatetxea.Desktop.Services;
using Jatetxea.Desktop.UI;

namespace Jatetxea.Desktop.Forms;

/// <summary>
/// TPV Barne-Txat leihoa — TCP Socket (:5555) eta NDJSON protokoloarekin denbora errealean konektatuta.
/// 1T Jatetxeko aplikazio guztiekin (JavaFX, KDS, BDS, Biltegia, Admin, Android) zuzenean komunikatzen da.
/// </summary>
public sealed class TxataForm : BaseTpvForm
{
    private readonly LangileaDto _langilea;
    private readonly ApiService _api;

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

    private TcpClient? _tcp;
    private StreamWriter? _writer;
    private StreamReader? _reader;
    private CancellationTokenSource? _cts;
    private readonly object _writeLock = new();

    private bool _txataBaimenduta;
    private string _unekoGela = "OROKORRA";
    private readonly Dictionary<string, List<(string SenderId, string SenderName, string Role, string Time, string Content, bool System)>> _roomMessages = new();

    private static readonly (string Code, string Label)[] DefaultRooms =
    {
        ("OROKORRA", "Talde Orokorra"),
        ("ZERBITZARIAK", "Zerbitzariak (Jantokia + Barra)"),
        ("SUKALDARIAK", "Sukaldariak"),
        ("BILTEGIKOAK", "Biltegikoak"),
        ("ADMIN_KUDEATZAILEAK", "Admin / Kudeatzaileak")
    };

    public TxataForm(LangileaDto langilea, IApiService api)
    {
        _langilea = langilea;
        _api = (api as ApiService) ?? new ApiService();

        Text = $"T1 Jatetxea · Barne Txata TCP ({_langilea.Izena})";
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.WarmLinen;

        _pnlTop = new Panel { Dock = DockStyle.Top, BackColor = Theme.MarbleWhite };
        _pnlTop.Paint += (_, e) =>
        {
            using var pen = new Pen(Theme.WarmTaupe, 1.2f);
            e.Graphics.DrawLine(pen, 0, _pnlTop.Height - 1, _pnlTop.Width, _pnlTop.Height - 1);
        };

        _lblTitle = new Label
        {
            Text = "BARNE TXATA (TCP)",
            Font = Theme.DisplayFont(14f),
            ForeColor = Theme.ChiantiPrimary,
            AutoSize = true
        };

        _lblStatusBadge = new Label
        {
            Text = "Konektatzen...",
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
        foreach (var r in DefaultRooms)
        {
            _cmbGela.Items.Add(new RoomItem(r.Code, r.Label));
        }
        _cmbGela.SelectedIndex = 0;
        _cmbGela.SelectedIndexChanged += async (_, _) =>
        {
            if (_cmbGela.SelectedItem is RoomItem item)
            {
                _unekoGela = item.Code;
                MarraztuUnekoGela();
                await EskatuHistorialaAsync(_unekoGela);
            }
        };

        _btnItxi = new Button { Text = "Itxi", AutoSize = false };
        Theme.StyleButton(_btnItxi, Theme.StoneMist, Theme.EspressoInk, Theme.WarmTaupe, radius: 10, fontSize: 9.5f);
        _btnItxi.Click += (_, _) => Close();

        _pnlTop.Controls.Add(_lblTitle);
        _pnlTop.Controls.Add(_lblStatusBadge);
        _pnlTop.Controls.Add(_cmbGela);
        _pnlTop.Controls.Add(_btnItxi);

        _pnlCenter = new Panel { Dock = DockStyle.Fill, BackColor = Theme.WarmLinen };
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

        _pnlBottom = new Panel { Dock = DockStyle.Bottom, BackColor = Theme.MarbleWhite };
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

        _btnBidali = new Button { Text = "Bidali", AutoSize = false };
        Theme.StyleButton(_btnBidali, Theme.ChiantiPrimary, Theme.MarbleWhite, null, radius: 10, fontSize: 9.5f);
        _btnBidali.Click += async (_, _) => await BidaliMezuaAsync();

        _lblInfo = new Label
        {
            Text = "TCP Socket zerbitzarira konektatzen...",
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

        Resize += (_, _) => EgokituResponsiveDiseinua();
        Load += async (_, _) =>
        {
            EgokituResponsiveDiseinua();
            await KonektatuTcpAsync();
        };

        FormClosed += (_, _) => DeskonektatuTcp();
    }

    public override void EgokituDpiAldaketan() => EgokituResponsiveDiseinua();

    private void EgokituResponsiveDiseinua()
    {
        int S(int px) => Theme.S(this, px);
        int padX = S(18);
        int gap = S(12);

        _lblStatusBadge.Padding = new Padding(S(10), S(5), S(10), S(5));
        _btnItxi.Size = new Size(S(92), S(40));
        _cmbGela.Width = S(220);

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

        _pnlCenter.Padding = new Padding(padX, S(14), padX, S(14));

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

    private string EbatziTxatHosta()
    {
        string? envHost = Environment.GetEnvironmentVariable("TXAT_HOST");
        if (!string.IsNullOrWhiteSpace(envHost)) return envHost.Trim();
        try
        {
            var uri = new Uri(_api.BaseUrl);
            if (!string.IsNullOrWhiteSpace(uri.Host) && uri.Host != "localhost" && uri.Host != "127.0.0.1")
                return uri.Host;
        }
        catch { }
        return "192.168.20.10";
    }

    private async Task KonektatuTcpAsync()
    {
        EguneratuTxatEgoeraUi(false, "TCP Socket zerbitzarira konektatzen...");
        _cts = new CancellationTokenSource();
        string primaryHost = EbatziTxatHosta();
        var candidates = primaryHost == "127.0.0.1"
            ? new[] { "127.0.0.1", "192.168.20.10" }
            : new[] { primaryHost, "127.0.0.1" };

        string? connectedHost = null;
        foreach (var host in candidates)
        {
            try
            {
                var client = new TcpClient();
                using var timeoutCts = new CancellationTokenSource(2500);
                await client.ConnectAsync(host, 5555, timeoutCts.Token);
                client.NoDelay = true;
                _tcp = client;
                connectedHost = host;
                break;
            }
            catch { }
        }

        if (_tcp == null || connectedHost == null)
        {
            EguneratuTxatEgoeraUi(false, $"Ezin izan da TCP Txat Zerbitzarira (:5555) konektatu ({string.Join(", ", candidates)}).");
            return;
        }

        var stream = _tcp.GetStream();
        _reader = new StreamReader(stream, new UTF8Encoding(false));
        _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

        _ = Task.Run(() => EntzunZerbitzariaAsync(_cts.Token));

        string pin = string.IsNullOrWhiteSpace(_api.UnekoPina) ? "admin" : _api.UnekoPina!;
        await BidaliPaketeaAsync(new
        {
            type = "AUTH_1T",
            mode = "JATETXEA_1T",
            username = _langilea.Erabiltzailea,
            password = pin
        });
    }

    private async Task EntzunZerbitzariaAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested && _reader != null)
            {
                string? line = await _reader.ReadLineAsync(ct);
                if (line == null) break;
                if (string.IsNullOrWhiteSpace(line)) continue;

                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                string type = root.TryGetProperty("type", out var tEl) ? tEl.GetString() ?? "" : "";

                if (IsDisposed) break;
                BeginInvoke(() => ProzesatuPaketeaUi(type, JsonDocument.Parse(line).RootElement));
            }
        }
        catch { }
        if (!IsDisposed && !ct.IsCancellationRequested)
        {
            BeginInvoke(() => EguneratuTxatEgoeraUi(false, "Zerbitzariarekin konexioa eten da."));
        }
    }

    private void ProzesatuPaketeaUi(string type, JsonElement root)
    {
        switch (type)
        {
            case "AUTH_OK":
                _txataBaimenduta = true;
                if (root.TryGetProperty("allowedRooms", out var roomsEl) && roomsEl.ValueKind == JsonValueKind.Array)
                {
                    _cmbGela.Items.Clear();
                    foreach (var r in roomsEl.EnumerateArray())
                    {
                        string code = r.GetString() ?? "OROKORRA";
                        string label = DefaultRooms.FirstOrDefault(x => x.Code == code).Label ?? code;
                        _cmbGela.Items.Add(new RoomItem(code, label));
                    }
                    if (_cmbGela.Items.Count > 0) _cmbGela.SelectedIndex = 0;
                }
                EguneratuTxatEgoeraUi(true, $"Konektatuta TCP :5555 zerbitzarira ({_langilea.Izena})");
                _ = EskatuHistorialaAsync(_unekoGela);
                break;

            case "AUTH_ERROR":
                string err = root.TryGetProperty("errorMessage", out var eEl) ? eEl.GetString() ?? "Errorea" : "Autentifikazio errorea";
                _txataBaimenduta = false;
                EguneratuTxatEgoeraUi(false, err);
                break;

            case "HISTORY_RES":
                string hRoom = root.TryGetProperty("roomId", out var hrEl) ? hrEl.GetString() ?? _unekoGela : _unekoGela;
                var list = new List<(string, string, string, string, string, bool)>();
                if (root.TryGetProperty("history", out var hEl) && hEl.ValueKind == JsonValueKind.Array)
                {
                    foreach (var m in hEl.EnumerateArray())
                    {
                        list.Add(ParseMessage(m, false));
                    }
                }
                _roomMessages[hRoom] = list;
                if (hRoom == _unekoGela) MarraztuUnekoGela();
                break;

            case "MSG_GROUP":
                string gRoom = root.TryGetProperty("roomId", out var grEl) ? grEl.GetString() ?? _unekoGela : _unekoGela;
                if (!_roomMessages.TryGetValue(gRoom, out var gList))
                {
                    gList = new List<(string, string, string, string, string, bool)>();
                    _roomMessages[gRoom] = gList;
                }
                gList.Add(ParseMessage(root, false));
                if (gRoom == _unekoGela) MarraztuUnekoGela();
                break;

            case "SYSTEM_NOTICE":
                string sRoom = root.TryGetProperty("roomId", out var srEl) ? srEl.GetString() ?? _unekoGela : _unekoGela;
                if (!_roomMessages.TryGetValue(sRoom, out var sList))
                {
                    sList = new List<(string, string, string, string, string, bool)>();
                    _roomMessages[sRoom] = sList;
                }
                sList.Add(ParseMessage(root, true));
                if (sRoom == _unekoGela) MarraztuUnekoGela();
                break;
        }
    }

    private static (string, string, string, string, string, bool) ParseMessage(JsonElement el, bool isSystem)
    {
        string senderId = el.TryGetProperty("senderId", out var s1) ? s1.GetString() ?? "" : "";
        string senderName = el.TryGetProperty("senderName", out var s2) ? s2.GetString() ?? senderId : senderId;
        string role = el.TryGetProperty("senderRole", out var s3) ? s3.GetString() ?? "" : "";
        string ts = el.TryGetProperty("timestamp", out var s4) ? s4.GetString() ?? "" : "";
        string content = el.TryGetProperty("content", out var s5) ? s5.GetString() ?? "" : "";
        string shortTime = ts.Length >= 16 ? ts.Substring(11, 5) : ts;
        return (senderId, senderName, role, shortTime, content, isSystem);
    }

    private void EguneratuTxatEgoeraUi(bool baimenduta, string info)
    {
        _txtMessage.Enabled = baimenduta;
        _btnBidali.Enabled = baimenduta;

        if (baimenduta)
        {
            _lblStatusBadge.Text = "● TCP Konektatuta";
            _lblStatusBadge.ForeColor = Theme.Success;
            _lblStatusBadge.BackColor = Theme.SuccessBg;
            _lblInfo.ForeColor = Theme.WarmSlate;
        }
        else
        {
            _lblStatusBadge.Text = "✕ Deskonektatuta";
            _lblStatusBadge.ForeColor = Theme.Danger;
            _lblStatusBadge.BackColor = Theme.DangerBg;
            _lblInfo.ForeColor = Theme.Danger;
        }
        _lblInfo.Text = info;
    }

    private void MarraztuUnekoGela()
    {
        _rtbMessages.Clear();
        if (!_roomMessages.TryGetValue(_unekoGela, out var mezuak) || mezuak.Count == 0)
        {
            _rtbMessages.SelectionColor = Theme.StoneMuted;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: false);
            _rtbMessages.AppendText("Oraindik ez dago mezurik gela honetan. Idatzi lehen mezua!\n");
            return;
        }

        foreach (var m in mezuak)
        {
            if (m.System)
            {
                _rtbMessages.SelectionColor = Theme.StoneMuted;
                _rtbMessages.SelectionFont = Theme.BodyFont(9.5f, bold: false);
                _rtbMessages.AppendText($"  • {m.Content}\n");
                continue;
            }

            bool nirea = m.SenderId.Equals(_langilea.Erabiltzailea, StringComparison.OrdinalIgnoreCase);

            _rtbMessages.SelectionColor = Theme.StoneMuted;
            _rtbMessages.SelectionFont = Theme.MonoFont(9f, bold: false);
            _rtbMessages.AppendText($"[{m.Time}] ");

            _rtbMessages.SelectionColor = nirea ? Theme.ChiantiPrimary : Theme.Info;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: true);
            _rtbMessages.AppendText($"{m.SenderName} ({m.Role}): ");

            _rtbMessages.SelectionColor = Theme.EspressoInk;
            _rtbMessages.SelectionFont = Theme.BodyFont(10f, bold: false);
            _rtbMessages.AppendText(m.Content + "\n");
        }

        _rtbMessages.SelectionStart = _rtbMessages.TextLength;
        _rtbMessages.ScrollToCaret();
    }

    private async Task EskatuHistorialaAsync(string roomId)
    {
        if (!_txataBaimenduta) return;
        await BidaliPaketeaAsync(new { type = "HISTORY_REQ", mode = "JATETXEA_1T", roomId });
    }

    private async Task BidaliMezuaAsync()
    {
        if (!_txataBaimenduta) return;
        string testua = _txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(testua)) return;

        await BidaliPaketeaAsync(new
        {
            type = "MSG_GROUP",
            mode = "JATETXEA_1T",
            roomId = _unekoGela,
            targetId = _unekoGela,
            content = testua
        });
        _txtMessage.Clear();
        _txtMessage.Focus();
    }

    private Task BidaliPaketeaAsync(object packet)
    {
        string json = JsonSerializer.Serialize(packet);
        return Task.Run(() =>
        {
            lock (_writeLock)
            {
                _writer?.WriteLine(json);
            }
        });
    }

    private void DeskonektatuTcp()
    {
        try
        {
            lock (_writeLock) { _writer?.WriteLine("{\"type\":\"DISCONNECT\"}"); }
        }
        catch { }
        try { _cts?.Cancel(); } catch { }
        try { _tcp?.Close(); } catch { }
    }

    private sealed record RoomItem(string Code, string Label)
    {
        public override string ToString() => Label;
    }
}
