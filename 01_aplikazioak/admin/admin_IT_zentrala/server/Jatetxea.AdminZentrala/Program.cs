using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Portua konfiguratu (0.0.0.0:5000 - IT Kontrol Zentrala)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
});

// CORS baimendu
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
builder.Services.AddHttpClient("AppHealth", client => client.Timeout = TimeSpan.FromSeconds(2));

// Kalkulatu erroko karpeta dinamikoki eta sendo
static string LocateProjectRoot(string baseDir)
{
    string? cur = baseDir;
    while (!string.IsNullOrEmpty(cur))
    {
        if (File.Exists(Path.Combine(cur, "docker-compose.yml")) ||
            Directory.Exists(Path.Combine(cur, "01_aplikazioak")))
        {
            return cur;
        }
        var parent = Directory.GetParent(cur);
        if (parent == null) break;
        cur = parent.FullName;
    }
    return AppContext.BaseDirectory;
}

string projectRoot = LocateProjectRoot(builder.Environment.ContentRootPath);
if (!File.Exists(Path.Combine(projectRoot, "docker-compose.yml")))
{
    projectRoot = LocateProjectRoot(AppContext.BaseDirectory);
}

string webRootCandidate = Path.Combine(projectRoot, "01_aplikazioak", "admin", "admin_IT_zentrala", "server", "Jatetxea.AdminZentrala", "wwwroot");
if (Directory.Exists(webRootCandidate))
{
    builder.Environment.WebRootPath = webRootCandidate;
    builder.Environment.WebRootFileProvider = new PhysicalFileProvider(webRootCandidate);
}

var app = builder.Build();
var azkenAppJarduera = new ConcurrentDictionary<string, DateTimeOffset>(StringComparer.OrdinalIgnoreCase);
string GetVmSshPassword() => Environment.GetEnvironmentVariable("JATETXEA_VM_SSH_PASSWORD")
    ?? Environment.GetEnvironmentVariable("JATETXEA_VM_SSH_PASSWORD", EnvironmentVariableTarget.User)
    ?? throw new InvalidOperationException("JATETXEA_VM_SSH_PASSWORD ez dago konfiguratuta.");
const string ubuntuSshHostKey = "SHA256:l1krvo/cl5OMMOSPrWGu/Y0lDxgzfYxgGvT4Zmo43ss";

app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();

// Osasun egiaztapena
app.MapGet("/health", () => Results.Ok(new { status = "OK", app = "Admin IT Zentrala", port = 5000 }));

// Ziurtatu erroan (/) IT Kontrol Zentralaren web interfazea (index.html) irekitzen dela beti
app.MapGet("/", async (HttpContext context) =>
{
    string indexPath = Path.Combine(app.Environment.WebRootPath ?? "", "index.html");
    if (!File.Exists(indexPath))
    {
        indexPath = Path.Combine(projectRoot, "01_aplikazioak", "admin", "admin_IT_zentrala", "server", "Jatetxea.AdminZentrala", "wwwroot", "index.html");
    }
    if (!File.Exists(indexPath))
    {
        indexPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "index.html");
    }
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(indexPath);
});

// Oinarrizko bideak kalkulatu
string dockerDir = Path.Combine(projectRoot, "02_azpiegitura_birtuala", "1T_Jatetxea_Entorno_Birtuala");
if (!Directory.Exists(dockerDir))
{
    dockerDir = Path.Combine(projectRoot, "1T_Jatetxea_Entorno_Birtuala");
}

string envJsonPath = Path.Combine(dockerDir, "config", "environments.json");
bool IsVirtualBoxProfile()
{
    using var config = JsonDocument.Parse(File.ReadAllText(envJsonPath));
    string profile = config.RootElement.GetProperty("active_profile").GetString()
        ?? throw new InvalidDataException("Sare profil aktiboa falta da.");
    return profile == "vbox_erronka";
}

string vmDir = Path.Combine(projectRoot, "02_azpiegitura_birtuala", "erronka_egitura");
if (!Directory.Exists(vmDir))
{
    vmDir = Path.Combine(projectRoot, "erronka_egitura");
}

string labDir = Path.Combine(projectRoot, "03_laborategi_fisikoa");
if (!Directory.Exists(labDir))
{
    labDir = Path.Combine(projectRoot, "laborategi_fisikoa");
}
string vboxPath = @"C:\Program Files\Oracle\VirtualBox\VBoxManage.exe";

// Auditoretza log-a
var auditLogs = new List<AuditLogItem>();

void LogAction(string user, string action, string details)
{
    auditLogs.Insert(0, new AuditLogItem(DateTime.Now.ToString("HH:mm:ss"), user, action, details));
    if (auditLogs.Count > 100) auditLogs.RemoveAt(auditLogs.Count - 1);
}

// ---------------------------------------------------------------------------
// 1. ADMIN TALDEAREN APIA
// ---------------------------------------------------------------------------
app.MapGet("/api/admins", () =>
{
    return Results.Ok(new[]
    {
        new { Id = "AnderU", Izena = "Ander Urien", Rola = "IT Lead / FullStack Arkitektoa" },
        new { Id = "Julen",  Izena = "Julen",       Rola = "Sare eta Suebaki Administratzailea" },
        new { Id = "Iker",   Izena = "Iker",        Rola = "Sistemen eta Birtualizazio Ingeniaria" },
        new { Id = "Aratz",  Izena = "Aratz",       Rola = "Zibersegurtasun eta Ebaluazio Teknikaria" }
    });
});

app.MapGet("/api/audit", () => Results.Ok(auditLogs));

// ---------------------------------------------------------------------------
// 2. DOCKER KUDEAKETA APIA (BANAKA, GUZTIAK ETA FLUXU KOORDINATUA)
// ---------------------------------------------------------------------------
app.MapGet("/api/docker/status", async () =>
{
    try
    {
        var output = await RunCommandAsync("docker", "compose ps --format json", dockerDir);
        var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var containers = new List<object>();

        foreach (var l in lines)
        {
            try
            {
                using var doc = JsonDocument.Parse(l);
                var root = doc.RootElement;
                containers.Add(new
                {
                    Name = root.TryGetProperty("Name", out var n) ? n.GetString() : "",
                    Service = root.TryGetProperty("Service", out var s) ? s.GetString() : "",
                    State = root.TryGetProperty("State", out var st) ? st.GetString() : "",
                    Status = root.TryGetProperty("Status", out var su) ? su.GetString() : "",
                    Publishers = root.TryGetProperty("Publishers", out var pb) ? pb.ToString() : ""
                });
            }
            catch { }
        }

        if (containers.Count == 0)
        {
            var psOut = await RunCommandAsync("docker", "ps -a --filter \"name=jatetxea_\" --format \"{{.Names}}|{{.Status}}|{{.State}}|{{.Ports}}\"", dockerDir);
            foreach (var pl in psOut.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = pl.Split('|');
                if (parts.Length >= 3)
                {
                    containers.Add(new
                    {
                        Name = parts[0],
                        Service = parts[0].Replace("jatetxea_", ""),
                        State = parts[2],
                        Status = parts[1],
                        Publishers = parts.Length > 3 ? parts[3] : ""
                    });
                }
            }
        }

        bool dockerDaemonOk = !output.Contains("failed to connect to the docker API") && !output.Contains("error during connect");

        return Results.Ok(new
        {
            Success = true,
            DockerRunning = dockerDaemonOk,
            Containers = containers
        });
    }
    catch (Exception ex)
    {
        return Results.Ok(new { Success = false, DockerRunning = false, Error = ex.Message, Containers = Array.Empty<object>() });
    }
});

// Docker Daemon atzeko planoan piztu (minimizatuta / RAM aurreztuz)
app.MapPost("/api/docker/daemon/start", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";

    // 1. Egiaztatu Docker martxan dagoen jada
    try
    {
        var checkOut = await RunCommandAsync("docker", "info --format \"{{.ServerVersion}}\"", dockerDir);
        if (!string.IsNullOrWhiteSpace(checkOut) && !checkOut.Contains("error") && !checkOut.Contains("failed to connect"))
        {
            LogAction(user, "DOCKER_DAEMON_CHECK", "Docker martxan dago jada.");
            return Results.Ok(new { Success = true, Message = "Docker martxan dago jada." });
        }
    }
    catch { }

    LogAction(user, "DOCKER_DAEMON_START", "Docker Desktop atzeko planoan (minimizatuta) pizten...");

    // 2. Docker Desktop bidea bilatu
    string[] posizioak = new[]
    {
        @"C:\Program Files\Docker\Docker\Docker Desktop.exe",
        Environment.ExpandEnvironmentVariables(@"%ProgramFiles%\Docker\Docker\Docker Desktop.exe"),
        Environment.ExpandEnvironmentVariables(@"%LOCALAPPDATA%\Programs\Docker\Docker\Docker Desktop.exe")
    };

    string? dockerExe = posizioak.FirstOrDefault(File.Exists);

    if (dockerExe == null)
    {
        return Results.Ok(new { Success = false, Message = "Ez da 'Docker Desktop.exe' aurkitu sistema eragilean." });
    }

    try
    {
        // Docker Desktop abiarazi leiho nagusia ireki gabe (minimizatuta / atzean, RAM aurreztuz)
        var psi = new ProcessStartInfo
        {
            FileName = dockerExe,
            Arguments = "--unattended --minimized",
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Minimized
        };
        Process.Start(psi);
    }
    catch (Exception ex)
    {
        return Results.Ok(new { Success = false, Message = $"Errorea Docker Desktop abiaraztean: {ex.Message}" });
    }

    // 3. Itxaron Docker Daemon erantzuteko prest egon arte (gehienez 36 segundo)
    bool konektatuta = false;
    for (int i = 0; i < 18; i++)
    {
        await Task.Delay(2000);
        try
        {
            var infoOut = await RunCommandAsync("docker", "info --format \"{{.ServerVersion}}\"", dockerDir);
            if (!string.IsNullOrWhiteSpace(infoOut) && !infoOut.Contains("error") && !infoOut.Contains("failed to connect"))
            {
                konektatuta = true;
                break;
            }
        }
        catch { }
    }

    if (konektatuta)
    {
        LogAction(user, "DOCKER_DAEMON_OK", "Docker Desktop atzeko planoan arrakastaz konektatu da.");
        return Results.Ok(new { Success = true, Message = "Docker Desktop arrakastaz piztu da atzeko planoan (minimizatuta)!" });
    }

    return Results.Ok(new { Success = false, Message = "Docker Desktop abiarazteko agindua bidali da, baina oraindik kargatzen ari da. Eguneratu segundo batzuk barru." });
});

// Docker Desktop prozesuak itzali (RAM memoria askatzeko)
app.MapPost("/api/docker/daemon/stop", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "DOCKER_DAEMON_STOP", "Docker Desktop itzaltzen eta memoria askatzen...");

    try
    {
        // Docker edukiontziak lehenengo gelditu modu ordenatuan
        await RunCommandAsync("docker", "compose stop", dockerDir);

        // Docker Desktop prozesuak gelditu
        await RunCommandAsync("powershell", "-NoProfile -Command \"Get-Process 'Docker Desktop','com.docker.backend','com.docker.build','docker-agent' -ErrorAction SilentlyContinue | Stop-Process -Force\"", dockerDir);

        LogAction(user, "DOCKER_DAEMON_STOP_OK", "Docker Desktop arrakastaz itzali da eta RAM memoria askatu da.");
        return Results.Ok(new { Success = true, Message = "Docker Desktop itzali da eta RAM memoria askatu da." });
    }
    catch (Exception ex)
    {
        return Results.Ok(new { Success = false, Message = $"Errorea Docker itzaltzean: {ex.Message}" });
    }
});

// Banakako ekintzak (start, stop, pause, unpause, restart)
app.MapPost("/api/docker/action/{service}/{action}", async (string service, string action, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    action = action.ToLowerInvariant();

    var validActions = new[] { "start", "stop", "restart", "pause", "unpause" };
    if (!validActions.Contains(action))
    {
        return Results.BadRequest(new { Success = false, Message = "Ekintza baliogabea. Baimenduak: start, stop, restart, pause, unpause" });
    }

    LogAction(user, $"DOCKER_{action.ToUpper()}", $"Zerbitzua: {service}");

    // Edukiontzi izena zerbitzu izenera mapatu
    string composeService = service switch
    {
        "jatetxea_mysql" => "jatetxea-db",
        "jatetxea_api" => "jatetxea-api",
        "jatetxea_web_php" => "jatetxea-web",
        "jatetxea_chat" => "jatetxea-chat",
        "jatetxea_kds_tv" => "jatetxea-kds-tv",
        "jatetxea_odoo_erp" => "jatetxea-odoo",
        "jatetxea_odoo_postgres" => "db-odoo",
        _ => service
    };

    string cmdArgs = (action == "start" && composeService == "jatetxea-api")
        ? "compose up -d --no-deps jatetxea-api"
        : $"compose {action} {composeService}";

    var outText = await RunCommandAsync("docker", cmdArgs, dockerDir);
    if (outText.Contains("no such service") || outText.Contains("No such container"))
    {
        outText = await RunCommandAsync("docker", $"{action} {service}", dockerDir);
    }

    // Datu-baseak abiaraztean kudeaketa web interfazeak ere ziurtatu
    if (action == "start")
    {
        if (composeService == "jatetxea-db")
        {
            _ = RunCommandAsync("docker", "compose up -d phpmyadmin adminer", dockerDir);
        }
        else if (composeService == "db-odoo")
        {
            _ = RunCommandAsync("docker", "compose up -d adminer", dockerDir);
        }
    }

    return Results.Ok(new { Success = true, Action = action, Service = service, Output = outText });
});

// Taldeko ekintzak (guztiak batera: up, down, pause, unpause, restart)
app.MapPost("/api/docker/all/{action}", async (string action, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    action = action.ToLowerInvariant();

    string cmdArgs = action switch
    {
        "up" => "compose up -d",
        "down" => "compose down",
        "pause" => "compose pause",
        "unpause" => "compose unpause",
        "restart" => "compose restart",
        "stop" => "compose stop",
        "start" => "compose start",
        _ => "compose ps"
    };

    LogAction(user, $"DOCKER_ALL_{action.ToUpper()}", "Edukiontzi guztiak aldi berean kudeatzen");
    var outText = await RunCommandAsync("docker", cmdArgs, dockerDir);
    return Results.Ok(new { Success = true, Action = action, Output = outText });
});

// FLUXU KOORDINATUA: URRATSEZ URRATSEKO ABIARAZTE INTEGRALA
app.MapPost("/api/docker/flow/start", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "FLUXU_KOORDINATUA_START", "Abiarazte koordinatua martxan (DB -> Backend -> Frontend)");

    var steps = new List<object>();

    // 1. URRATSA: Datu-Baseak (MySQL + PostgreSQL + phpMyAdmin + Adminer)
    var step1 = await RunCommandAsync("docker", "compose up -d jatetxea-db db-odoo phpmyadmin adminer", dockerDir);
    steps.Add(new { Phase = 1, Name = "Datu-Baseak (MySQL 3308, PostgreSQL 5432, phpMyAdmin 8081, Adminer 8082)", Status = "Martxan jarrita", Output = step1 });
    await Task.Delay(2500); // DB initializazio tartea

    // 2. URRATSA: Backend eta API Zentrala (.NET API + Chat)
    var step2 = await RunCommandAsync("docker", "compose up -d jatetxea-api jatetxea-chat", dockerDir);
    steps.Add(new { Phase = 2, Name = "Backend eta Negozio Logika (API 5050 & Chat 3001)", Status = "Martxan jarrita", Output = step2 });
    await Task.Delay(2000);

    // 3. URRATSA: Bezeroak, Web Publikoa eta KDS Pantailak
    var step3 = await RunCommandAsync("docker", "compose up -d jatetxea-web jatetxea-kds-tv jatetxea-odoo", dockerDir);
    steps.Add(new { Phase = 3, Name = "Frontend eta Kudeaketa (Web PHP 8085, KDS TV 8086, Odoo 8070)", Status = "Martxan jarrita", Output = step3 });

    return Results.Ok(new { Success = true, Message = "Fluxu koordinatua arrakastaz burutu da.", Steps = steps });
});

// FLUXU KOORDINATUA: URRATSEZ URRATSEKO GELDITZE SEGURUA
app.MapPost("/api/docker/flow/stop", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "FLUXU_KOORDINATUA_STOP", "Gelditze koordinatua martxan (Frontend -> Backend -> DB)");

    var steps = new List<object>();

    // 1. URRATSA: Frontendak itzali lehenik (eskaera berririk ez sartzeko)
    var step1 = await RunCommandAsync("docker", "compose stop jatetxea-web jatetxea-kds-tv jatetxea-odoo", dockerDir);
    steps.Add(new { Phase = 1, Name = "Frontendak Gelditu (Web, KDS TV, Odoo)", Output = step1 });

    // 2. URRATSA: Backend API eta Txata itzali
    var step2 = await RunCommandAsync("docker", "compose stop jatetxea-api jatetxea-chat", dockerDir);
    steps.Add(new { Phase = 2, Name = "Backend Zerbitzuak Gelditu (API, Chat)", Output = step2 });

    // 3. URRATSA: Datu-baseak segurtasunez ixtea (datu ustelkeria ekiditeko)
    var step3 = await RunCommandAsync("docker", "compose stop jatetxea-db db-odoo", dockerDir);
    steps.Add(new { Phase = 3, Name = "Datu-Baseak Seguru Itzali (MySQL, Postgres)", Output = step3 });

    return Results.Ok(new { Success = true, Message = "Gelditze koordinatua amaituta.", Steps = steps });
});

app.MapGet("/api/docker/logs/{service}", async (string service) =>
{
    var outText = await RunCommandAsync("docker", $"compose logs --tail=60 {service}", dockerDir);
    return Results.Ok(new { Service = service, Logs = outText });
});

// ---------------------------------------------------------------------------
// 3. VIRTUALBOX MAKINA BIRTUALEEN APIA
// ---------------------------------------------------------------------------
app.MapGet("/api/vbox/status", async () =>
{
    if (!File.Exists(vboxPath))
    {
        return Results.Ok(new { Success = false, Installed = false, Message = "VBoxManage.exe ez da aurkitu sisteman." });
    }

    try
    {
        var runningOut = await RunCommandAsync(vboxPath, "list runningvms", vmDir);
        var specs = new[]
        {
            new { Name = "Erronka-OPNsense",      SshPort = 2231, RdpPort = 0,    WebPort = 8443, ApiPort = 0    },
            new { Name = "Erronka-WinServer2025", SshPort = 2232, RdpPort = 3391, WebPort = 0,    ApiPort = 3309 },
            new { Name = "Erronka-Ubuntu",        SshPort = 2230, RdpPort = 0,    WebPort = 8088, ApiPort = 5051 },
            new { Name = "Erronka-Windows11-Pro", SshPort = 2222, RdpPort = 3392, WebPort = 0,    ApiPort = 0    }
        };

        var vmTasks = specs.Select(async s =>
        {
            bool isRunning = runningOut.Contains($"\"{s.Name}\"");
            int memMb = 0;
            int cpus = 0;
            int cpuCap = 100;
            int vramMb = 0;
            try
            {
                var info = await RunCommandAsync(vboxPath, $"showvminfo \"{s.Name}\" --machinereadable", vmDir);
                foreach (var line in info.Split('\n'))
                {
                    var trimmed = line.Trim();
                    if (trimmed.StartsWith("memory=") && int.TryParse(trimmed[7..], out int m)) memMb = m;
                    else if (trimmed.StartsWith("cpus=") && int.TryParse(trimmed[5..], out int c)) cpus = c;
                    else if (trimmed.StartsWith("cpuexecutioncap=") && int.TryParse(trimmed[16..], out int cap)) cpuCap = cap;
                    else if (trimmed.StartsWith("vram=") && int.TryParse(trimmed[5..], out int vr)) vramMb = vr;
                }
            }
            catch { }

            bool sshOpen = isRunning && s.SshPort > 0 && (await TestPortWithLatencyAsync("127.0.0.1", s.SshPort, 500)).Online;
            bool rdpOpen = isRunning && s.RdpPort > 0 && (await TestPortWithLatencyAsync("127.0.0.1", s.RdpPort, 500)).Online;
            bool webOpen = isRunning && s.WebPort > 0 && (await TestPortWithLatencyAsync("127.0.0.1", s.WebPort, 500)).Online;
            bool apiOpen = isRunning && s.ApiPort > 0 && (await TestPortWithLatencyAsync("127.0.0.1", s.ApiPort, 500)).Online;

            return new
            {
                Name = s.Name,
                Running = isRunning,
                Status = isRunning ? "Running" : "Stopped",
                MemoryMb = memMb,
                Cpus = cpus,
                CpuCap = cpuCap,
                VramMb = vramMb,
                SshPort = s.SshPort,
                SshOpen = sshOpen,
                RdpPort = s.RdpPort,
                RdpOpen = rdpOpen,
                WebPort = s.WebPort,
                WebOpen = webOpen,
                ApiPort = s.ApiPort,
                ApiOpen = apiOpen
            };
        });

        var vms = await Task.WhenAll(vmTasks);
        return Results.Ok(new { Success = true, Installed = true, Vms = vms, Host = HostMemoryHelper.GetHostResources() });
    }
    catch (Exception ex)
    {
        return Results.Ok(new { Success = false, Error = ex.Message });
    }
});

// Portatilaren RAM fisikoa, memoria birtuala (commit) eta CPU nukleoak denbora errealean
app.MapGet("/api/system/resources", () =>
{
    return Results.Ok(new { Success = true, Host = HostMemoryHelper.GetHostResources() });
});

// VirtualBox VM baten CPU muga (zuzenean edo itzalita) eta RAM/vCPU (itzalita) eguneratu
app.MapPost("/api/vbox/resources/{vm}", async (string vm, VmResourceUpdateRequest req, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    string[] allowedVms = { "Erronka-OPNsense", "Erronka-WinServer2025", "Erronka-Ubuntu", "Erronka-Windows11-Pro" };
    string? matchedVm = allowedVms.FirstOrDefault(v => v.Equals(vm, StringComparison.OrdinalIgnoreCase));
    if (matchedVm == null)
    {
        return Results.BadRequest(new { Success = false, Message = $"Makina ezezaguna: {vm}" });
    }

    if (!File.Exists(vboxPath))
    {
        return Results.BadRequest(new { Success = false, Message = "VBoxManage.exe ez da aurkitu." });
    }

    try
    {
        var runningOut = await RunCommandAsync(vboxPath, "list runningvms", vmDir);
        bool isRunning = runningOut.Contains($"\"{matchedVm}\"");
        var changes = new List<string>();

        if (req.CpuCap.HasValue)
        {
            int cap = Math.Clamp(req.CpuCap.Value, 20, 100);
            string args = isRunning
                ? $"controlvm \"{matchedVm}\" cpuexecutioncap {cap}"
                : $"modifyvm \"{matchedVm}\" --cpuexecutioncap {cap}";
            await RunCommandAsync(vboxPath, args, vmDir);
            changes.Add($"CPU muga %{cap}");
        }

        if (req.MemoryMb.HasValue || req.Cpus.HasValue)
        {
            if (isRunning)
            {
                return Results.BadRequest(new
                {
                    Success = false,
                    Message = "RAM edo vCPU aldatzeko, makina itzalita egon behar da. CPU muga (%) bakarrik alda daiteke martxan dagoenean."
                });
            }

            var modArgs = new List<string> { $"modifyvm \"{matchedVm}\"" };
            if (req.MemoryMb.HasValue)
            {
                int mem = Math.Clamp(req.MemoryMb.Value, 512, 16384);
                modArgs.Add($"--memory {mem}");
                changes.Add($"RAM {mem} MB");
            }
            if (req.Cpus.HasValue)
            {
                int c = Math.Clamp(req.Cpus.Value, 1, Math.Max(1, Environment.ProcessorCount));
                modArgs.Add($"--cpus {c}");
                changes.Add($"{c} vCPU");
            }
            await RunCommandAsync(vboxPath, string.Join(" ", modArgs), vmDir);
        }

        string summary = changes.Count > 0 ? string.Join(", ", changes) : "Aldaketarik ez";
        LogAction(user, "VBOX_RESOURCES", $"{matchedVm}: {summary}");
        return Results.Ok(new { Success = true, Message = $"{matchedVm} eguneratuta: {summary}" });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Success = false, Message = ex.Message });
    }
});

// Urruneko sarbide zuzena ireki (SSH, RDP, WebGUI edo 06_makina_birtual_sistema karpeta)
app.MapPost("/api/vbox/connect/{vm}/{protocol}", (string vm, string protocol, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    string proto = protocol.ToLowerInvariant();
    string vmLower = vm.ToLowerInvariant();
    LogAction(user, $"VBOX_CONNECT_{proto.ToUpperInvariant()}", $"Makina: {vm}");

    string docsDir = Path.Combine(projectRoot, "06_makina_birtual_sistema");

    if (proto == "folder")
    {
        if (Directory.Exists(docsDir))
        {
            LaunchInteractiveProcess("explorer.exe", $"\"{docsDir}\"", docsDir);
            return Results.Ok(new { Success = true, Message = "06_makina_birtual_sistema karpeta irekita." });
        }
        return Results.BadRequest(new { Success = false, Message = "06_makina_birtual_sistema karpeta ez da aurkitu." });
    }

    if (proto == "rdp" && (vmLower.Contains("winserver") || vmLower.Contains("windows11")))
    {
        bool isWin11 = vmLower.Contains("windows11");
        int rdpPort = isWin11 ? 3392 : 3391;
        string rdpUser = isWin11 ? "JATETXEA\\anderu" : ".\\ander";
        string rdpFile = Path.Combine(Path.GetTempPath(), isWin11 ? "jatetxea_windows11.rdp" : "jatetxea_winserver2025.rdp");
        File.WriteAllText(rdpFile,
            $"full address:s:127.0.0.1:{rdpPort}\r\n" +
            $"username:s:{rdpUser}\r\n" +
            (isWin11 ? "enablecredsspsupport:i:0\r\n" : "") +
            "prompt for credentials:i:1\r\n" +
            "screen mode id:i:2\r\n" +
            "smart sizing:i:1\r\n" +
            "desktopwidth:i:1920\r\n" +
            "desktopheight:i:1080\r\n");

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{rdpFile}\"",
                UseShellExecute = true
            });
        }
        catch
        {
            LaunchInteractiveProcess("mstsc.exe", $"\"{rdpFile}\"", projectRoot);
        }

        return Results.Ok(new { Success = true, Message = $"{vm} Control Remoto (RDP 127.0.0.1:{rdpPort}) irekita." });
    }

    if (proto == "ssh")
    {
        bool isWindows11 = vmLower == "erronka-windows11-pro";
        string sshHost = vmLower.Contains("opnsense")
            ? "root@127.0.0.1"
            : isWindows11 ? "1t-jatetxea@127.0.0.1" : "ander@127.0.0.1";
        int sshPort = isWindows11
            ? 2222
            : vmLower.Contains("opnsense")
            ? 2231
            : vmLower.Contains("winserver") ? 2232 : 2230;
        string sshOptions = isWindows11
            ? "-o StrictHostKeyChecking=ask -o IdentitiesOnly=yes -i \"$env:USERPROFILE\\.ssh\\id_ed25519\""
            : "-o StrictHostKeyChecking=no";

        string safeName = new string(vm.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
        string psScript = Path.Combine(Path.GetTempPath(), $"jatetxea_ssh_{safeName}.ps1");
        File.WriteAllText(psScript,
            "$env:SSH_ASKPASS_REQUIRE = 'never'\r\n" +
            $"$host.UI.RawUI.WindowTitle = '1T Jatetxea - {vm} (PowerShell SSH)'\r\n" +
            $"Write-Host '======================================================' -ForegroundColor Cyan\r\n" +
            $"Write-Host '  1T JATETXEA - {vm} (SSH :{sshPort})' -ForegroundColor Cyan\r\n" +
            "Write-Host '  Pasahitza eskatzen bada, idatzi; ez da pantailan agertuko.' -ForegroundColor DarkGray\r\n" +
            $"Write-Host '======================================================' -ForegroundColor Cyan\r\n" +
            $"ssh {sshOptions} -p {sshPort} {sshHost}\r\n" +
            "if ($LASTEXITCODE -ne 0) { Write-Host 'SSH konexioak huts egin du. Egiaztatu erabiltzailea, pasahitza eta makinaren egoera.' -ForegroundColor Red }\r\n");

        Process.Start(new ProcessStartInfo
        {
            FileName = "conhost.exe",
            Arguments = $"powershell.exe -NoExit -ExecutionPolicy Bypass -File \"{psScript}\"",
            WorkingDirectory = projectRoot,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        });
        return Results.Ok(new { Success = true, Message = $"PowerShell SSH terminala irekita: ssh -p {sshPort} {sshHost}" });
    }

    if (proto == "web")
    {
        string url = vmLower.Contains("opnsense")
            ? "http://127.0.0.1:8443"
            : "http://127.0.0.1:8088";
        LaunchInteractiveProcess("cmd.exe", $"/c start \"\" \"{url}\"", projectRoot);
        return Results.Ok(new { Success = true, Message = $"Nabigatzailean irekita: {url}" });
    }

    if (proto == "api")
    {
        string url = vmLower.Contains("ubuntu")
            ? "http://127.0.0.1:5051/swagger"
            : "http://127.0.0.1:5051/health";
        LaunchInteractiveProcess("cmd.exe", $"/c start \"\" \"{url}\"", projectRoot);
        return Results.Ok(new { Success = true, Message = $"API dokumentazioa irekita: {url}" });
    }

    return Results.BadRequest(new { Success = false, Message = $"Protokolo ezezaguna: {protocol}" });
});

// 3 makina birtualetako zerbitzuen egoera erreala aztertu.
app.MapGet("/api/vbox/health-check", async () =>
{
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };

    async Task<object> ProbeHttp(string id, string name, string vm, string url)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var resp = await http.GetAsync(url);
            sw.Stop();
            string body = await resp.Content.ReadAsStringAsync();
            string detail = $"HTTP {(int)resp.StatusCode} ({resp.ReasonPhrase})";
            if (id == "dmz_api" && resp.IsSuccessStatusCode)
            {
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(body);
                    string st = doc.RootElement.TryGetProperty("status", out var sEl) ? sEl.GetString() ?? "" : "";
                    string db = doc.RootElement.TryGetProperty("database", out var dEl) ? dEl.GetString() ?? "" : "";
                    string srv = doc.RootElement.TryGetProperty("server", out var svEl) ? svEl.GetString() ?? "" : "";
                    detail = $"{st} · DB: {db} ({srv})";
                }
                catch { }
            }
            return new { Id = id, Name = name, Vm = vm, Url = url, Online = resp.IsSuccessStatusCode, LatencyMs = sw.ElapsedMilliseconds, Detail = detail };
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new { Id = id, Name = name, Vm = vm, Url = url, Online = false, LatencyMs = sw.ElapsedMilliseconds, Detail = ex.Message };
        }
    }

    async Task<object> ProbeTcp(string id, string name, string vm, string host, int port, string okText)
    {
        var (online, ms) = await TestPortWithLatencyAsync(host, port, 1200);
        return new
        {
            Id = id,
            Name = name,
            Vm = vm,
            Url = $"{host}:{port}",
            Online = online,
            LatencyMs = ms,
            Detail = online ? okText : "Portua itxita edo makina itzalita"
        };
    }

    async Task<object> ProbePostgres()
    {
        string ubuntuSshPassword = GetVmSshPassword();
        var sw = Stopwatch.StartNew();
        bool? online = null;
        string detail;
        var psi = new ProcessStartInfo
        {
            FileName = "plink.exe",
            Arguments = $"-batch -hostkey \"{ubuntuSshHostKey}\" -P 2230 -pw \"{ubuntuSshPassword}\" ander@127.0.0.1 \"docker exec jatetxea_odoo_postgres pg_isready -q -h 127.0.0.1 -U odoo -d jatetxea_odoo\"",
            WorkingDirectory = projectRoot,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        try
        {
            using var process = Process.Start(psi) ?? throw new InvalidOperationException("SSH prozesua ezin izan da abiarazi.");
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            try
            {
                await process.WaitForExitAsync(timeout.Token);
                string error = await errorTask;
                await outputTask;
                if (process.ExitCode == 0)
                {
                    online = true;
                    detail = "PostgreSQL pg_isready: konexioak onartzen";
                }
                else if (process.ExitCode == 1 && string.IsNullOrWhiteSpace(error))
                {
                    online = false;
                    detail = "PostgreSQL ez dago prest";
                }
                else
                {
                    detail = "Ezin izan da PostgreSQL egoera egiaztatu (SSH edo Docker)";
                    Console.Error.WriteLine($"PostgreSQL egiaztapenak huts egin du (exit {process.ExitCode}): {error}");
                }
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
                detail = "PostgreSQL egiaztapenaren denbora agortu da";
                Console.Error.WriteLine(detail);
            }
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException)
        {
            detail = "Ezin izan da PostgreSQL egoera egiaztatu (SSH)";
            Console.Error.WriteLine($"PostgreSQL egiaztapenak huts egin du: {ex.Message}");
        }
        sw.Stop();
        return new { Id = "dmz_postgres", Name = "DMZ PostgreSQL 15 (jatetxea_odoo)", Vm = "Erronka-Ubuntu", Url = "jatetxea_odoo_postgres:5432", Online = online, LatencyMs = sw.ElapsedMilliseconds, Detail = detail };
    }

    var checks = await Task.WhenAll(
        ProbeHttp("dmz_api",       "DMZ REST API (.NET 10)",      "Erronka-Ubuntu",        "http://127.0.0.1:5051/health"),
        ProbeHttp("dmz_web",       "DMZ Web Publikoa (PHP 8.4)", "Erronka-Ubuntu",        "http://127.0.0.1:8088"),
        ProbeHttp("dmz_odoo",      "DMZ Odoo 17 ERP",            "Erronka-Ubuntu",        "http://127.0.0.1:8069/web/login"),
        ProbeTcp ("lan_mysql",     "LAN MySQL 8.4 (jatetxea_db)","Erronka-WinServer2025", "127.0.0.1", 3309, "MySQL TCP 3306/3309 aktibo"),
        ProbePostgres(),
        ProbeTcp ("lan_rdp",       "WinServer Control Remoto",   "Erronka-WinServer2025", "127.0.0.1", 3391, "RDP (3389/3391) prest"),
        ProbeTcp ("opnsense_gui",  "OPNsense WebGUI",            "Erronka-OPNsense",      "127.0.0.1", 8443, "WebGUI (:8443) portua irekita"),
        ProbeTcp ("opnsense_ssh",  "OPNsense SSH / Suebakia",    "Erronka-OPNsense",      "127.0.0.1", 2231, "SSH (2231) aktibo")
    );

    return Results.Ok(new
    {
        Success = true,
        CheckedAt = DateTime.Now.ToString("HH:mm:ss"),
        Checks = checks
    });
});

// VM barruko zerbitzuen kontrol zuzena (start / stop / restart SSH bidez)
app.MapPost("/api/vbox/service/{id}/{action}", async (string id, string action, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    string svcId = id.ToLowerInvariant();
    string act = action.ToLowerInvariant();
    LogAction(user, $"VBOX_SVC_{act.ToUpperInvariant()}", $"Zerbitzua: {svcId}");

    string pw = GetVmSshPassword();
    string args = "";
    if (svcId == "dmz_api" || svcId == "dmz_web" || svcId == "dmz_odoo")
    {
        string container = svcId switch { "dmz_api" => "jatetxea_api_dmz", "dmz_odoo" => "jatetxea_odoo_erp", _ => "jatetxea_web_dmz" };
        string dockerAct = act switch { "start" => "start", "stop" => "stop", _ => "restart" };
        string remoteCmd = $"echo '{pw}' | sudo -S docker {dockerAct} {container}";
        args = $"-batch -hostkey \"SHA256:l1krvo/cl5OMMOSPrWGu/Y0lDxgzfYxgGvT4Zmo43ss\" -P 2230 -pw \"{pw}\" ander@127.0.0.1 \"{remoteCmd}\"";
    }
    else if (svcId == "lan_mysql" || svcId == "lan_rdp")
    {
        string winSvc = svcId == "lan_mysql" ? "MySQL84" : "TermService";
        string psAct = act switch { "start" => $"Start-Service {winSvc}", "stop" => $"Stop-Service {winSvc} -Force", _ => $"Restart-Service {winSvc} -Force" };
        args = $"-batch -hostkey \"SHA256:5So9tWeThNqWRGpW28u2N9xHh6KTArugyd+AMZVLQYU\" -P 2232 -pw \"{pw}\" ander@127.0.0.1 \"powershell -NoProfile -Command \\\"{psAct}\\\"\"";
    }
    else if (svcId == "opnsense_gui" || svcId == "opnsense_ssh")
    {
        string opnCmd = svcId == "opnsense_gui" ? "configctl webgui restart" : "configctl filter reload";
        args = $"-batch -hostkey \"SHA256:tGuOiRAvWDByTJmCP7Z1eb4uemlzOo4vju6ulbHSJnw\" -P 2231 -pw \"{pw}\" root@127.0.0.1 \"{opnCmd}\"";
    }
    else
    {
        return Results.BadRequest(new { Success = false, Message = $"Zerbitzu ezezaguna: {id}" });
    }

    string output = await RunCommandAsync("plink.exe", args, projectRoot);
    return Results.Ok(new { Success = true, Id = svcId, Action = act, Message = $"{svcId} -> {act} burututa.", Output = output });
});

// 3 makina birtualetako zuzeneko zerbitzuak eta Ubuntuko Docker egoera
app.MapGet("/api/vbox/live-services", async () =>
{
    string pw = GetVmSshPassword();
    const string hkUbuntu = ubuntuSshHostKey;
    const string hkWin    = "SHA256:5So9tWeThNqWRGpW28u2N9xHh6KTArugyd+AMZVLQYU";
    const string hkOpn    = "SHA256:tGuOiRAvWDByTJmCP7Z1eb4uemlzOo4vju6ulbHSJnw";

    static List<string> CleanLines(string raw) =>
        raw.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
           .Select(l => l.Trim())
           .Where(l => !string.IsNullOrWhiteSpace(l)
                    && !l.StartsWith("[sudo:", StringComparison.OrdinalIgnoreCase)
                    && !l.StartsWith("Keyboard-interactive", StringComparison.OrdinalIgnoreCase)
                    && !l.StartsWith("End of keyboard-interactive", StringComparison.OrdinalIgnoreCase)
                    && !l.StartsWith("#< CLIXML", StringComparison.OrdinalIgnoreCase)
                    && !l.StartsWith("<Objs ", StringComparison.OrdinalIgnoreCase))
           .ToList();

    var ubuntuTask = Task.Run(async () =>
    {
        string cmd = $"echo '{pw}' | sudo -S docker ps -a --format '{{{{.Names}}}}|{{{{.Image}}}}|{{{{.State}}}}|{{{{.Status}}}}|{{{{.Ports}}}}' 2>/dev/null; echo '---SYS---'; systemctl is-active docker ssh 2>/dev/null || true";
        string args = $"-batch -hostkey \"{hkUbuntu}\" -P 2230 -pw \"{pw}\" ander@127.0.0.1 \"{cmd}\"";
        var (success, raw, error) = await RunLiveServiceCommandAsync(args, projectRoot);
        if (!success)
            return new { Online = false, Containers = new List<object>(), SystemServices = new List<object>(), Error = error };
        var lines = CleanLines(raw);
        var containers = new List<object>();
        var sysServices = new List<object>();
        bool inSys = false;
        string[] sysNames = { "docker", "ssh" };
        int sysIdx = 0;
        foreach (var line in lines)
        {
            if (line == "---SYS---") { inSys = true; continue; }
            if (!inSys)
            {
                var p = line.Split('|');
                if (p.Length >= 4)
                {
                    string state = p[2].Trim().ToLowerInvariant();
                    containers.Add(new
                    {
                        Name = p[0].Trim(),
                        Image = p[1].Trim(),
                        State = state,
                        Status = p[3].Trim(),
                        Ports = p.Length >= 5 ? p[4].Trim() : "",
                        Running = state == "running"
                    });
                }
            }
            else if (sysIdx < sysNames.Length)
            {
                string st = line.Trim().ToLowerInvariant();
                sysServices.Add(new { Name = sysNames[sysIdx++], Status = st, Running = st == "active" });
            }
        }
        return new { Online = lines.Count > 0, Containers = containers, SystemServices = sysServices, Error = (string?)null };
    });

    var winTask = Task.Run(async () =>
    {
        string psScript = "$ProgressPreference='SilentlyContinue'; Get-Service MySQL84,DHCPServer,NTDS,LanmanServer,TermService,sshd -EA SilentlyContinue | ForEach-Object { \"$($_.Name)|$($_.Status)|$($_.DisplayName)\" }";
        string b64 = Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(psScript));
        string args = $"-batch -hostkey \"{hkWin}\" -P 2232 -pw \"{pw}\" ander@127.0.0.1 \"powershell -NoProfile -NonInteractive -EncodedCommand {b64}\"";
        var (success, raw, error) = await RunLiveServiceCommandAsync(args, projectRoot);
        if (!success)
            return new { Online = false, Services = new List<object>(), Error = error };
        var services = new List<object>();
        foreach (var line in CleanLines(raw))
        {
            var p = line.Split('|');
            if (p.Length >= 3)
            {
                string st = p[1].Trim();
                services.Add(new
                {
                    Name = p[0].Trim(),
                    Status = st,
                    DisplayName = p[2].Trim(),
                    Running = st.Equals("Running", StringComparison.OrdinalIgnoreCase)
                });
            }
        }
        return new { Online = services.Count > 0, Services = services, Error = (string?)null };
    });

    var opnTask = Task.Run(async () =>
    {
        string args = $"-batch -hostkey \"{hkOpn}\" -P 2231 -pw \"{pw}\" root@127.0.0.1 \"pgrep -l 'lighttpd|unbound|sshd|kea|dhcpd|syslog-ng'\"";
        var (success, raw, error) = await RunLiveServiceCommandAsync(args, projectRoot);
        if (!success)
            return new { Online = false, Services = new List<object>(), Error = error };
        var lines = CleanLines(raw);
        var runningProcs = lines.Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault() ?? "").ToHashSet(StringComparer.OrdinalIgnoreCase);
        var svcDefs = new (string Id, string Label, string[] Procs)[]
        {
            ("lighttpd",  "WebGUI (lighttpd)",    new[] { "lighttpd" }),
            ("unbound",   "DNS Resolver (unbound)",new[] { "unbound" }),
            ("sshd",      "SSH Zerbitzaria",       new[] { "sshd" }),
            ("dhcp",      "DHCP Zerbitzaria",      new[] { "kea-dhcp4", "dhcpd" }),
            ("syslog",    "Log Zerbitzaria",       new[] { "syslog-ng" })
        };
        var services = svcDefs.Select(d =>
        {
            bool up = d.Procs.Any(pr => runningProcs.Contains(pr));
            return (object)new { Name = d.Id, DisplayName = d.Label, Status = up ? "Running" : "Stopped", Running = up };
        }).ToList();
        return new { Online = lines.Count > 0, Services = services, Error = (string?)null };
    });

    await Task.WhenAll(ubuntuTask, winTask, opnTask);
    return Results.Ok(new
    {
        Success = true,
        CheckedAt = DateTime.Now.ToString("HH:mm:ss"),
        Ubuntu = ubuntuTask.Result,
        WinServer = winTask.Result,
        Opnsense = opnTask.Result
    });
});

// Ubuntuko Docker edukiontziaren kontrol zuzena (start / stop / restart)
app.MapPost("/api/vbox/docker/{container}/{action}", async (string container, string action, HttpContext ctx) =>
{
    if (!System.Text.RegularExpressions.Regex.IsMatch(container, @"^[a-zA-Z0-9_.-]+$"))
        return Results.BadRequest(new { Success = false, Message = "Edukiontzi izen baliogabea." });

    string act = action.ToLowerInvariant() switch { "start" => "start", "stop" => "stop", _ => "restart" };
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, $"DOCKER_{act.ToUpperInvariant()}", $"Ubuntu Docker: {container}");

    string pw = GetVmSshPassword();
    string remoteCmd = $"echo '{pw}' | sudo -S docker {act} {container} 2>&1";
    string args = $"-batch -hostkey \"SHA256:l1krvo/cl5OMMOSPrWGu/Y0lDxgzfYxgGvT4Zmo43ss\" -P 2230 -pw \"{pw}\" ander@127.0.0.1 \"{remoteCmd}\"";
    string output = await RunCommandAsync("plink.exe", args, projectRoot);
    return Results.Ok(new { Success = true, Container = container, Action = act, Message = $"Docker {container} -> {act} burututa.", Output = output });
});

// Makina birtualetako zuzeneko log-ak eta erroreak irakurtzeko endpoint-a
app.MapGet("/api/vbox/logs/{target}", async (string target, int? lines) =>
{
    int n = Math.Clamp(lines ?? 60, 10, 200);
    string pw = GetVmSshPassword();
    const string hkUbuntu = "SHA256:l1krvo/cl5OMMOSPrWGu/Y0lDxgzfYxgGvT4Zmo43ss";
    const string hkWin    = "SHA256:5So9tWeThNqWRGpW28u2N9xHh6KTArugyd+AMZVLQYU";
    const string hkOpn    = "SHA256:tGuOiRAvWDByTJmCP7Z1eb4uemlzOo4vju6ulbHSJnw";

    string args;
    string tgt = target.ToLowerInvariant();
    if (tgt == "ubuntu_api" || tgt == "ubuntu_web" || tgt == "ubuntu_odoo")
    {
        string container = tgt switch { "ubuntu_api" => "jatetxea_api_dmz", "ubuntu_odoo" => "jatetxea_odoo_erp", _ => "jatetxea_web_dmz" };
        string cmd = $"echo '{pw}' | sudo -S docker logs --tail {n} {container} 2>&1";
        args = $"-batch -hostkey \"{hkUbuntu}\" -P 2230 -pw \"{pw}\" ander@127.0.0.1 \"{cmd}\"";
    }
    else if (tgt == "ubuntu_syslog")
    {
        string cmd = $"echo '{pw}' | sudo -S journalctl -n {n} --no-pager -u docker -u ssh 2>&1";
        args = $"-batch -hostkey \"{hkUbuntu}\" -P 2230 -pw \"{pw}\" ander@127.0.0.1 \"{cmd}\"";
    }
    else if (tgt == "win_mysql")
    {
        string psScript = $"$ProgressPreference='SilentlyContinue'; $f = Get-ChildItem 'C:\\ProgramData\\MySQL\\MySQL Server 8.4\\Data\\*.err' -EA SilentlyContinue | Select-Object -First 1; if ($f) {{ Get-Content $f.FullName -Tail {n} }} else {{ 'Ez da MySQL .err fitxategirik aurkitu.' }}";
        string b64 = Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(psScript));
        args = $"-batch -hostkey \"{hkWin}\" -P 2232 -pw \"{pw}\" ander@127.0.0.1 \"powershell -NoProfile -NonInteractive -EncodedCommand {b64}\"";
    }
    else if (tgt == "win_events")
    {
        string psScript = $"$ProgressPreference='SilentlyContinue'; Get-WinEvent -FilterHashtable @{{LogName='System','Application'; Level=1,2,3}} -MaxEvents {n} -EA SilentlyContinue | ForEach-Object {{ \"$($_.TimeCreated.ToString('yyyy-MM-dd HH:mm:ss')) [$($_.LevelDisplayName)] $($_.ProviderName): $(($_.Message -replace '[\\r\\n]+',' ').Trim())\" }}";
        string b64 = Convert.ToBase64String(System.Text.Encoding.Unicode.GetBytes(psScript));
        args = $"-batch -hostkey \"{hkWin}\" -P 2232 -pw \"{pw}\" ander@127.0.0.1 \"powershell -NoProfile -NonInteractive -EncodedCommand {b64}\"";
    }
    else if (tgt == "opn_system" || tgt == "opn_filter")
    {
        string logFile = tgt == "opn_system" ? "/var/log/system/latest.log" : "/var/log/filter/latest.log";
        args = $"-batch -hostkey \"{hkOpn}\" -P 2231 -pw \"{pw}\" root@127.0.0.1 \"tail -n {n} {logFile}\"";
    }
    else
    {
        return Results.BadRequest(new { Success = false, Message = $"Log iturri ezezaguna: {target}" });
    }

    string raw = await RunCommandAsync("plink.exe", args, projectRoot);
    var logLines = raw.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
        .Where(l => !l.StartsWith("[sudo:", StringComparison.OrdinalIgnoreCase)
                 && !l.StartsWith("Keyboard-interactive", StringComparison.OrdinalIgnoreCase)
                 && !l.StartsWith("End of keyboard-interactive", StringComparison.OrdinalIgnoreCase)
                 && !l.StartsWith("#< CLIXML", StringComparison.OrdinalIgnoreCase)
                 && !l.StartsWith("<Objs ", StringComparison.OrdinalIgnoreCase))
        .ToList();

    int errCount = logLines.Count(l =>
        System.Text.RegularExpressions.Regex.IsMatch(l, @"\b(error|err|fail|failed|exception|critical|fatal|denied|refused|unhealthy|warn|warning|block)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase));

    return Results.Ok(new
    {
        Success = true,
        Target = tgt,
        CheckedAt = DateTime.Now.ToString("HH:mm:ss"),
        Lines = logLines,
        ErrorCount = errCount
    });
});

app.MapPost("/api/vbox/start-all", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "VBOX_START_ALL", "VirtualBox 3 makinak headless moduan abiarazten");

    string scriptPath = Path.Combine(vmDir, "hasi_makinak_headless.ps1");
    if (File.Exists(scriptPath))
    {
        _ = Task.Run(() => RunCommandAsync("powershell", $"-ExecutionPolicy Bypass -File \"{scriptPath}\"", vmDir));
        return Results.Ok(new { Success = true, Message = "Makinak atzeko planoan abiarazten ari dira." });
    }

    string[] vms = { "Erronka-Ubuntu", "Erronka-OPNsense", "Erronka-WinServer2025" };
    foreach (var vm in vms)
    {
        _ = RunCommandAsync(vboxPath, $"startvm \"{vm}\" --type headless", vmDir);
    }
    return Results.Ok(new { Success = true, Message = "VBoxManage bidez abiarazten (headless)." });
});

// VirtualBox makinak pantailarekin (GUI / Normal) abiarazteko endpoint berria
app.MapPost("/api/vbox/start-all-gui", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "VBOX_START_ALL_GUI", "VirtualBox 3 makinak pantailarekin (GUI) abiarazten");

    string[] vms = { "Erronka-OPNsense", "Erronka-WinServer2025", "Erronka-Ubuntu" };
    foreach (var vm in vms)
    {
        _ = RunCommandAsync(vboxPath, $"startvm \"{vm}\" --type gui", vmDir);
    }
    return Results.Ok(new { Success = true, Message = "VirtualBox makinak pantaila irekiaz abiarazten ari dira." });
});

// Banakako makina birtualen kontrola (GUI ireki, Headless, ACPI Gelditu, Reset, Pause, Resume)
app.MapPost("/api/vbox/action/{vm}/{action}", async (string vm, string action, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    action = action.ToLowerInvariant();
    LogAction(user, $"VBOX_{action.ToUpper()}", $"Makina: {vm}");

    string result = action switch
    {
        "start-gui" => await RunCommandAsync(vboxPath, $"startvm \"{vm}\" --type gui", vmDir),
        "start-headless" => await RunCommandAsync(vboxPath, $"startvm \"{vm}\" --type headless", vmDir),
        "stop" => await RunCommandAsync(vboxPath, $"controlvm \"{vm}\" acpipowerbutton", vmDir),
        "reset" => await RunCommandAsync(vboxPath, $"controlvm \"{vm}\" reset", vmDir),
        "pause" => await RunCommandAsync(vboxPath, $"controlvm \"{vm}\" pause", vmDir),
        "resume" => await RunCommandAsync(vboxPath, $"controlvm \"{vm}\" resume", vmDir),
        "poweroff" => await RunCommandAsync(vboxPath, $"controlvm \"{vm}\" poweroff", vmDir),
        _ => "Ekintza ezezaguna"
    };

    return Results.Ok(new { Success = true, Vm = vm, Action = action, Output = result });
});

app.MapPost("/api/vbox/stop-all", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "VBOX_STOP_ALL", "VirtualBox makinak segurtasunez gelditzen (ACPI)");

    string[] vms = { "Erronka-WinServer2025", "Erronka-Ubuntu", "Erronka-OPNsense" };
    foreach (var vm in vms)
    {
        _ = RunCommandAsync(vboxPath, $"controlvm \"{vm}\" acpipowerbutton", vmDir);
    }
    return Results.Ok(new { Success = true, Message = "Itzaltze seinalea (ACPI) bidalita makina guztiei." });
});

// ---------------------------------------------------------------------------
// 3.1 APLIKAZIOAK EXEKUTATZEKO / IREKITZEKO ENDPOINT-A (WEB & MAHAIGAINA & MUGIKORRAK)
// ---------------------------------------------------------------------------
app.MapPost("/api/apps/launch/{appId}", async (string appId, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "APP_LAUNCH", $"Aplikazioa exekutatzen: {appId}");

    string appsDir = Path.Combine(projectRoot, "01_aplikazioak");

    switch (appId.ToLowerInvariant())
    {
        case "web":
        case "jatetxea-web":
        case "web_php":
            if (IsVirtualBoxProfile())
                return Results.Ok(new { Success = true, IsUrl = true, Url = "http://127.0.0.1:8088/", Message = "Ubuntuko VMaren weba irekitzen (8088)." });
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d jatetxea-db jatetxea-api jatetxea-web", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:8085", Message = "Web PHP bezeroa abiarazten eta irekitzen (8085)..." });

        case "odoo":
        case "jatetxea-odoo":
        case "odoo_erp":
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d db-odoo jatetxea-odoo", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:8070", Message = "1T Jatetxea Odoo 17 ERP irekitzen (8070)..." });

        case "kds_tv":
        case "jatetxea-kds-tv":
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d jatetxea-kds-tv", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:8086", Message = "Sukaldeko KDS TV pantaila irekitzen (8086)..." });

        case "android_tv":
        case "kds_android":
        case "sukaldea_kds_android_tv":
            string androidPath = Directory.Exists(Path.Combine(appsDir, "sukalde_langileak", "sukaldea_kds_android_tv"))
                ? Path.Combine(appsDir, "sukalde_langileak", "sukaldea_kds_android_tv")
                : Path.Combine(appsDir, "sukaldea_kds_android_tv");
            if (Directory.Exists(androidPath))
            {
                string[] studioCandidates = new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "android-studio", "bin", "studio64.exe"),
                    @"C:\Program Files\Android\Android Studio\bin\studio64.exe",
                    @"C:\Program Files\Android Studio\bin\studio64.exe"
                };
                string? studioExe = studioCandidates.FirstOrDefault(File.Exists);
                if (studioExe != null)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c start \"Android Studio - Sukaldea KDS\" \"{studioExe}\" \"{androidPath}\"",
                        WorkingDirectory = androidPath,
                        UseShellExecute = true
                    });
                    return Results.Ok(new { Success = true, IsUrl = false, Message = "Sukaldea Android TV (Jetpack Compose) proiektua Android Studion irekita." });
                }
                else
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c start explorer.exe \"{androidPath}\"",
                        WorkingDirectory = androidPath,
                        UseShellExecute = true
                    });
                    return Results.Ok(new { Success = true, IsUrl = false, Message = "Sukaldea Android TV (Jetpack Compose) proiektuaren karpeta irekita." });
                }
            }
            return Results.Ok(new { Success = false, Message = "sukaldea_kds_android_tv karpeta ez da aurkitu." });

        case "zerbitzaria_android":
        case "zerbitzaria_komandera_android":
        case "komandera_android":
            string komanderaPath = Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "zerbitzaria_komandera_android"))
                ? Path.Combine(appsDir, "zerbitzari_langileak", "zerbitzaria_komandera_android")
                : Path.Combine(appsDir, "zerbitzaria_komandera_android");
            if (Directory.Exists(komanderaPath))
            {
                string[] studioCandidates = new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "android-studio", "bin", "studio64.exe"),
                    @"C:\Program Files\Android\Android Studio\bin\studio64.exe",
                    @"C:\Program Files\Android Studio\bin\studio64.exe"
                };
                string? studioExe = studioCandidates.FirstOrDefault(File.Exists);
                if (studioExe != null)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c start \"Android Studio - Zerbitzaria Komandera\" \"{studioExe}\" \"{komanderaPath}\"",
                        WorkingDirectory = komanderaPath,
                        UseShellExecute = true
                    });
                    return Results.Ok(new { Success = true, IsUrl = false, Message = "Zerbitzaria Komandera Android (Jetpack Compose) proiektua Android Studion irekita." });
                }
                else
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c start explorer.exe \"{komanderaPath}\"",
                        WorkingDirectory = komanderaPath,
                        UseShellExecute = true
                    });
                    return Results.Ok(new { Success = true, IsUrl = false, Message = "Zerbitzaria Komandera Android (Jetpack Compose) proiektuaren karpeta irekita." });
                }
            }
            return Results.Ok(new { Success = false, Message = "zerbitzaria_komandera_android karpeta ez da aurkitu." });

        case "api":
        case "jatetxea-api":
        case "backend_api":
        case "backend_rest_api_csharp":
        case "swagger":
            if (IsVirtualBoxProfile())
                return Results.Ok(new { Success = true, IsUrl = true, Url = "http://127.0.0.1:5051/", Message = "Ubuntuko VMaren REST APIa irekitzen (5051)." });
            // 1. REST APIa bakarrik abiarazi Dockerren (datu-basea itzalita badago ere martxan jartzeko)
            _ = RunCommandAsync("docker", "compose up -d --no-deps jatetxea-api", dockerDir);

            // 2. Kontsolako terminal-leiho erreala abiarazi zuzenean logak bistaratzeko
            string apiDir = Directory.Exists(Path.Combine(appsDir, "admin", "backend_rest_api_csharp"))
                ? Path.Combine(appsDir, "admin", "backend_rest_api_csharp")
                : Path.Combine(appsDir, "backend_rest_api_csharp");
            string batPath = Path.Combine(apiDir, "hasi_api_kontsola.bat");

            if (File.Exists(batPath))
            {
                LaunchInteractiveProcess(batPath, "", apiDir);
            }

            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:5050/", Message = "ASP.NET Core REST API eta kontsolako logak irekita." });

        case "api_terminal":
        case "api_logs":
        case "api_console":
            string apiDirTerm = Directory.Exists(Path.Combine(appsDir, "admin", "backend_rest_api_csharp"))
                ? Path.Combine(appsDir, "admin", "backend_rest_api_csharp")
                : Path.Combine(appsDir, "backend_rest_api_csharp");
            string ps1PathTerm = Path.Combine(apiDirTerm, "hasi_api_kontsola.ps1");
            string batPathTerm = Path.Combine(apiDirTerm, "hasi_api_kontsola.bat");

            // PowerShell bidez (pwsh edo powershell) zuzenean terminalean ireki
            if (File.Exists(ps1PathTerm))
            {
                LaunchPowerShellScript(ps1PathTerm, apiDirTerm);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "ASP.NET Core REST APIren terminaleko pantaila (PowerShell) irekita." });
            }
            if (File.Exists(batPathTerm))
            {
                LaunchInteractiveProcess(batPathTerm, "", apiDirTerm);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "ASP.NET Core REST APIren terminaleko pantaila irekita." });
            }
            return Results.Ok(new { Success = false, Message = "hasi_api_kontsola.ps1 fitxategia ez da aurkitu." });

        case "chat":
        case "jatetxea-chat":
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d jatetxea-chat", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:3001", Message = "Barne Txat zerbitzaria irekitzen (3001)." });

        case "phpmyadmin":
        case "mysql_web":
        case "mysql":
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d jatetxea-db phpmyadmin", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:8081", Message = "phpMyAdmin MySQL kudeatzailea abiarazten eta irekitzen (8081)..." });

        case "mysql_raw":
        case "mysql_socket":
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:3308", Message = "MySQL zerbitzariaren socket/TCP ataka gordina (3308) irekitzen (soilik zerbitzua martxan dagoela egiaztatzeko)..." });

        case "adminer":
        case "postgres_web":
        case "postgres":
            _ = Task.Run(async () =>
            {
                await RunCommandAsync("docker", "compose up -d db-odoo adminer", dockerDir);
            });
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://localhost:8082/?pgsql=db-odoo&username=odoo&db=jatetxea_odoo", Message = "Adminer PostgreSQL kudeatzailea abiarazten eta irekitzen (8082)..." });

        case "opnsense":
        case "opnsense_web":
            return Results.Ok(new { Success = true, IsUrl = true, Url = "http://127.0.0.1:8443/", Message = "OPNsense WebGUI irekita (http://127.0.0.1:8443/)." });

        case "csharp":
        case "desktop_csharp":
        case "desktop_tpv_csharp":
        case "tpv":
            string csharpDir = Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "desktop_tpv_csharp"))
                ? Path.Combine(appsDir, "zerbitzari_langileak", "desktop_tpv_csharp")
                : Path.Combine(appsDir, "desktop_csharp");
            try
            {
                foreach (var p in Process.GetProcessesByName("Jatetxea.Desktop"))
                {
                    try { p.Kill(); } catch { }
                }
            }
            catch { }

            string[] csharpExeCandidates = new[]
            {
                Path.Combine(csharpDir, "bin", "Release", "net10.0-windows", "Jatetxea.Desktop.exe"),
                Path.Combine(csharpDir, "bin", "Debug", "net10.0-windows", "Jatetxea.Desktop.exe"),
                Path.Combine(csharpDir, "bin", "Release", "net10.0-windows", "win-x64", "Jatetxea.Desktop.exe"),
                Path.Combine(csharpDir, "bin", "Debug", "net10.0-windows", "win-x64", "Jatetxea.Desktop.exe")
            };

            string? csharpExe = csharpExeCandidates
                .Where(File.Exists)
                .OrderByDescending(File.GetLastWriteTimeUtc)
                .FirstOrDefault();

            // Egiaztatu iturburu-koderen bat (.cs / .csproj / appsettings.json) .exe baino berriagoa den
            string csharpProject = Path.Combine(csharpDir, "Jatetxea.Desktop.csproj");
            bool needsRebuild = csharpExe == null;
            if (!needsRebuild && Directory.Exists(csharpDir))
            {
                DateTime exeTime = File.GetLastWriteTimeUtc(csharpExe!);
                DateTime latestSource = Directory.EnumerateFiles(csharpDir, "*.*", SearchOption.AllDirectories)
                    .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                             && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                             && (f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                              || f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
                              || f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
                              || f.EndsWith(".resx", StringComparison.OrdinalIgnoreCase)))
                    .Select(File.GetLastWriteTimeUtc)
                    .DefaultIfEmpty(DateTime.MinValue)
                    .Max();
                if (latestSource > exeTime) needsRebuild = true;
            }

            if (needsRebuild && File.Exists(csharpProject))
            {
                await RunCommandAsync("dotnet", $"build \"{csharpProject}\" -c Release", csharpDir);
                csharpExe = csharpExeCandidates
                    .Where(File.Exists)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault();
            }

            if (csharpExe != null && File.Exists(csharpExe))
            {
                string csharpBinDir = Path.GetDirectoryName(csharpExe)!;
                LaunchInteractiveProcess(csharpExe, "", csharpBinDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = $"C# TPV Areto & Kutxazaina (azken bertsioa) ireki da: {Path.GetFileName(Path.GetDirectoryName(csharpBinDir))}" });
            }

            string csharpBat = Path.Combine(csharpDir, "hasi_tpv_mahaigaina.bat");
            if (File.Exists(csharpBat))
            {
                LaunchInteractiveProcess(csharpBat, "", csharpDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "C# TPV Areto & Kutxazaina aplikazioa irekitzen (hasi_tpv_mahaigaina.bat bidez)..." });
            }
            return Results.Ok(new { Success = false, Message = "Ez da hasi_tpv_mahaigaina.bat edo Jatetxea.Desktop.exe aurkitu." });

        case "kudeaketa_desktop_java":
        case "admin_desktop_java":
            string managerJavaDir = Path.Combine(appsDir, "admin", "admin_desktop_java", "admin_desktop_java");
            string managerJavaLauncher = Path.Combine(managerJavaDir, "hasi_kudeaketa_mahaigaina.bat");
            if (!File.Exists(managerJavaLauncher))
            {
                managerJavaDir = Path.Combine(appsDir, "admin", "admin_desktop_java");
                managerJavaLauncher = Path.Combine(managerJavaDir, "hasi_kudeaketa_mahaigaina.bat");
            }
            if (File.Exists(managerJavaLauncher))
            {
                LaunchInteractiveProcess(managerJavaLauncher, "", managerJavaDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "Jatetxeko Kudeaketa JavaFX abiarazten..." });
            }
            return Results.BadRequest(new { Success = false, Message = "Kudeaketa JavaFX abiarazlea ez da aurkitu." });

        case "javafx":
        case "desktop_javafx":
        case "kds_javafx":
        case "sukaldea_kds":
        case "sukaldea":
            string sukaldeDir = Path.Combine(appsDir, "sukalde_langileak", "desktop_sukaldea_kds");
            string batSukalde = Path.Combine(sukaldeDir, "hasi_sukaldea_kds.bat");
            if (File.Exists(batSukalde))
            {
                LaunchInteractiveProcess(batSukalde, "", sukaldeDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "JavaFX Sukaldea (KDS) irekitzen (hasi_sukaldea_kds.bat bidez)..." });
            }
            return Results.Ok(new { Success = false, Message = "Sukaldea KDS proiektua ez da aurkitu." });

        case "barra_bds":
        case "barra":
            string barraDir = Path.Combine(appsDir, "zerbitzari_langileak", "desktop_barra_bds");
            string batBarra = Path.Combine(barraDir, "hasi_barra_bds.bat");
            if (File.Exists(batBarra))
            {
                LaunchInteractiveProcess(batBarra, "", barraDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "JavaFX Barra (BDS) irekitzen (hasi_barra_bds.bat bidez)..." });
            }
            return Results.Ok(new { Success = false, Message = "Barra BDS proiektua ez da aurkitu." });

        case "biltegia_stock":
        case "biltegia":
            string biltegiDir = Path.Combine(appsDir, "biltegi_langileak", "desktop_biltegia_stock");
            string batBiltegi = Path.Combine(biltegiDir, "hasi_biltegia_stock.bat");
            if (File.Exists(batBiltegi))
            {
                LaunchInteractiveProcess(batBiltegi, "", biltegiDir);
                return Results.Ok(new { Success = true, IsUrl = false, Message = "JavaFX Biltegia (Stock) irekitzen (hasi_biltegia_stock.bat bidez)..." });
            }
            return Results.Ok(new { Success = false, Message = "Biltegia Stock proiektua ez da aurkitu." });

        case "mobile_bezeroa":
        case "mobile_bezeroa_flutter":
        case "flutter_bezeroa":
            string bezeroaDir = Directory.Exists(Path.Combine(appsDir, "bezeroak", "mobile_bezeroa_flutter"))
                ? Path.Combine(appsDir, "bezeroak", "mobile_bezeroa_flutter")
                : Path.Combine(appsDir, "mobile_bezeroa_flutter");
            if (Directory.Exists(bezeroaDir))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c start \"1T Jatetxea - Flutter Bezeroa (Web)\" cmd /c \"flutter run -d chrome\"",
                    WorkingDirectory = bezeroaDir,
                    UseShellExecute = true
                });
                return Results.Ok(new { Success = true, IsUrl = false, Message = "Flutter Bezero Mugikorra (Chrome Web moduan) abiarazten..." });
            }
            return Results.Ok(new { Success = false, Message = "mobile_bezeroa_flutter karpeta ez da aurkitu." });

        case "mobile_zerbitzaria":
        case "mobile_zerbitzaria_flutter":
        case "flutter_zerbitzaria":
            string zerbitzariaDir = Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "mobile_zerbitzaria_flutter"))
                ? Path.Combine(appsDir, "zerbitzari_langileak", "mobile_zerbitzaria_flutter")
                : Path.Combine(appsDir, "mobile_zerbitzaria_flutter");
            if (Directory.Exists(zerbitzariaDir))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c start \"1T Jatetxea - Flutter Zerbitzaria (Web)\" cmd /c \"flutter run -d chrome\"",
                    WorkingDirectory = zerbitzariaDir,
                    UseShellExecute = true
                });
                return Results.Ok(new { Success = true, IsUrl = false, Message = "Flutter Zerbitzari Komandera (Chrome Web moduan) abiarazten..." });
            }
            return Results.Ok(new { Success = false, Message = "mobile_zerbitzaria_flutter karpeta ez da aurkitu." });

        case "admin_mobile":
        case "mobile_admin":
        case "admin_android":
            _ = Task.Run(async () =>
            {
                string adbPath = @"D:\Android\Sdk\platform-tools\adb.exe";
                if (!File.Exists(adbPath)) adbPath = "adb";

                // 1. Port forwarding reverse ezarri mugikorrerako
                await RunCommandAsync(adbPath, "reverse tcp:5000 tcp:5000", appsDir);
                await RunCommandAsync(adbPath, "reverse tcp:5050 tcp:5050", appsDir);

                // 2. Aplikazioa gailuan abiarazi
                await RunCommandAsync(adbPath, "shell am start -n eus.goierri.jatetxea.adminzentrala/.MainActivity", appsDir);
            });
            return Results.Ok(new { Success = true, IsUrl = false, Message = "1T IT Kontrol Zentrala mugikorrean abiarazten (USB / WiFi)..." });

        default:
            return Results.BadRequest(new { Success = false, Message = $"Aplikazio ezezaguna: {appId}" });
    }
});

// ---------------------------------------------------------------------------
// 3.2 PROIEKTUAREN KARPETA ESPLORATZAILEAN IREKITZEKO ENDPOINT-A
// ---------------------------------------------------------------------------
app.MapPost("/api/apps/open-folder/{appId}", (string appId, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "APP_FOLDER_OPEN", $"Aplikazioaren karpeta irekitzen: {appId}");

    string appsDir = Path.Combine(projectRoot, "01_aplikazioak");
    string targetDir = appId.ToLowerInvariant() switch
    {
        "csharp" or "desktop_csharp" or "desktop_tpv_csharp" or "tpv" => Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "desktop_tpv_csharp"))
            ? Path.Combine(appsDir, "zerbitzari_langileak", "desktop_tpv_csharp")
            : Path.Combine(appsDir, "desktop_csharp"),
        "javafx" or "desktop_javafx" or "kds_javafx" or "sukaldea_kds" or "sukaldea" => Path.Combine(appsDir, "sukalde_langileak", "desktop_sukaldea_kds"),
        "barra_bds" or "barra" => Path.Combine(appsDir, "zerbitzari_langileak", "desktop_barra_bds"),
        "biltegia_stock" or "biltegia" => Path.Combine(appsDir, "biltegi_langileak", "desktop_biltegia_stock"),
        "javafx_core" or "javafx_parent" or "komunak" => Path.Combine(appsDir, "admin", "komunak"),
        "kudeaketa_desktop_java" or "admin_desktop_java" => Path.Combine(appsDir, "admin", "admin_desktop_java"),
        "mobile_bezeroa" or "mobile_bezeroa_flutter" or "flutter_bezeroa" => Directory.Exists(Path.Combine(appsDir, "bezeroak", "mobile_bezeroa_flutter"))
            ? Path.Combine(appsDir, "bezeroak", "mobile_bezeroa_flutter")
            : Path.Combine(appsDir, "mobile_bezeroa_flutter"),
        "mobile_zerbitzaria" or "mobile_zerbitzaria_flutter" or "flutter_zerbitzaria" => Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "mobile_zerbitzaria_flutter"))
            ? Path.Combine(appsDir, "zerbitzari_langileak", "mobile_zerbitzaria_flutter")
            : Path.Combine(appsDir, "mobile_zerbitzaria_flutter"),
        "android_tv" or "sukaldea_kds_android_tv" => Directory.Exists(Path.Combine(appsDir, "sukalde_langileak", "sukaldea_kds_android_tv"))
            ? Path.Combine(appsDir, "sukalde_langileak", "sukaldea_kds_android_tv")
            : Path.Combine(appsDir, "sukaldea_kds_android_tv"),
        "zerbitzaria_android" or "zerbitzaria_komandera_android" or "komandera_android" => Directory.Exists(Path.Combine(appsDir, "zerbitzari_langileak", "zerbitzaria_komandera_android"))
            ? Path.Combine(appsDir, "zerbitzari_langileak", "zerbitzaria_komandera_android")
            : Path.Combine(appsDir, "zerbitzaria_komandera_android"),
        "web" or "web_php" or "web_php_bezeroak" => Directory.Exists(Path.Combine(appsDir, "bezeroak", "web_php_bezeroak"))
            ? Path.Combine(appsDir, "bezeroak", "web_php_bezeroak")
            : Path.Combine(appsDir, "web_php"),
        "odoo" or "odoo_erp" => Directory.Exists(Path.Combine(appsDir, "admin", "odoo_erp"))
            ? Path.Combine(appsDir, "admin", "odoo_erp")
            : Path.Combine(appsDir, "odoo_erp"),
        "bezeroak" => Path.Combine(appsDir, "bezeroak"),
        "api" or "backend_api" or "backend_rest_api_csharp" => Directory.Exists(Path.Combine(appsDir, "admin", "backend_rest_api_csharp"))
            ? Path.Combine(appsDir, "admin", "backend_rest_api_csharp")
            : Path.Combine(appsDir, "backend_rest_api_csharp"),
        "admin_mobile" or "mobile_admin" => Path.Combine(appsDir, "admin", "admin_IT_zentrala", "mobile_android"),
        "admin_zentrala" or "admin_it_zentrala" => Path.Combine(appsDir, "admin", "admin_IT_zentrala"),
        _ => Path.Combine(appsDir, appId)
    };

    if (Directory.Exists(targetDir))
    {
        LaunchInteractiveProcess("explorer.exe", $"\"{targetDir}\"", targetDir);
        return Results.Ok(new { Success = true, Path = targetDir, Message = $"Karpeta irekita: {Path.GetFileName(targetDir)}" });
    }

    return Results.BadRequest(new { Success = false, Message = $"Karpeta ez da aurkitu: {targetDir}" });
});

// ---------------------------------------------------------------------------
// 4. ZERBITZUEN KATALOGOA, UBIKAZIOA, FLUXUAK ETA SEKURITATEA
// ---------------------------------------------------------------------------
var zerbitzuenKatalogoa = new[]
{
    new ServiceDefinition(
        Id: "mysql",
        Izena: "MySQL Datu-Basea",
        Mota: "Datu-Base Nagusia",
        Host: "127.0.0.1",
        Port: 3308,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "jatetxea-db",
        Fluxua: "ASP.NET Core APIak (portu 5000) eta Odoo sistemak kontsultatzen dute TCP/IP socket bidez (portu 3306 barnean, 3308 kanpoan). Bezeroek eta Web publikoak EZIN dute zuzenean DB kontsultatu.",
        Segurtasuna: "Erabiltzaile eta pasahitz zifratua. Zero-Trust printzipioa: DMZtik konexio zuzenak blokeatuta OPNsense suebakian. Soilik LANeko APIak du sarbidea.",
        Protokoloa: "MySQL Protocol (TCP / SSL gaitua)",
        HealthCheck: "SELECT 1 / TCP Port 3308"
    ),
    new ServiceDefinition(
        Id: "phpmyadmin",
        Izena: "jatetxea_phpmyadmin",
        Mota: "Datu-Basearen Web Kudeatzailea",
        Host: "127.0.0.1",
        Port: 8081,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "phpmyadmin",
        Fluxua: "MySQL datu-basea web interfazetik kudeatzeko tresna (localhost:8081).",
        Segurtasuna: "LAN barruko kudeaketa-panela; MySQL kredentzialekin autentifikatzen da.",
        Protokoloa: "HTTP (phpMyAdmin 5.2)",
        HealthCheck: "GET http://localhost:8081/",
        AppUrl: "http://localhost:8081",
        AppLauncherId: "phpmyadmin"
    ),
    new ServiceDefinition(
        Id: "api",
        Izena: "ASP.NET Core REST API",
        Mota: "Backend Zentrala",
        Host: "127.0.0.1",
        Port: 5050,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "jatetxea-api",
        Fluxua: "Bezero guztiek (Web PHP, C# TPV, JavaFX KDS, Flutter mugikorrak) hemen zentralizatzen dute negozio logika. HTTP/JSON REST APIa. Sukaldeko egoerak WebSocket/Polling bidez hedatzen ditu.",
        Segurtasuna: "JWT Bearer Token autentifikazioa. HTTPS / TLS 1.3 euskarria. Swagger dokumentazioa babestua. CORS politika baimendutako jatorriekin soilik.",
        Protokoloa: "HTTP/1.1 eta HTTP/2 (REST JSON)",
        HealthCheck: "GET http://localhost:5050/",
        AppUrl: "http://localhost:5050/",
        AppLauncherId: "api"
    ),
    new ServiceDefinition(
        Id: "web",
        Izena: "Web PHP Frontend",
        Mota: "Frontend Publikoa",
        Host: "127.0.0.1",
        Port: 8085,
        Makina: "Erronka-Ubuntu / Docker Portatila",
        Gunea: "DMZ Publikoa",
        Vlan: "VLAN 20",
        DockerService: "jatetxea-web",
        Fluxua: "Kanpoko bezeroek Internetetik ikusten dute (Apache 2.4 + PHP 8.4). Karta, ordutegiak eta erreserbak kontsultatzen ditu. Barneko APIarekin komunikatzen da (DMZ -> LAN baimenduta portu 5000ra).",
        Segurtasuna: "DMZ gune isolatuan kokatua. Apache segurtasun moduluak (mod_security, headers). Ezin du LANeko beste zerbitzaririk ukitu, soilik APIaren 5000 ataka.",
        Protokoloa: "HTTP / HTTPS (Apache 2.4 MPM Event)",
        HealthCheck: "GET http://localhost:8085",
        AppUrl: "http://localhost:8085",
        AppLauncherId: "web"
    ),
    new ServiceDefinition(
        Id: "chat",
        Izena: "Barne Txat Zerbitzaria",
        Mota: "Denbora Errealeko Komunikazioa",
        Host: "127.0.0.1",
        Port: 3001,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "jatetxea-chat",
        Fluxua: "Zerbitzarien, sukaldearen eta kudeatzaileen arteko mezu azkarrak trukatzeko (WebSocket bidez). Eskaeren aldaketak berehala jakinarazten ditu.",
        Segurtasuna: "WebSocket bidezko autentifikazioa (Handshake tokena). Barne LAN sarera soilik mugatua.",
        Protokoloa: "WebSocket / Socket.IO (TCP 3001)",
        HealthCheck: "GET http://localhost:3001/socket.io/",
        AppUrl: "http://localhost:3001",
        AppLauncherId: "chat"
    ),
    new ServiceDefinition(
        Id: "kds_tv",
        Izena: "Sukaldea KDS TV",
        Mota: "Pantaila / Bistaratzailea",
        Host: "127.0.0.1",
        Port: 8086,
        Makina: "Sukaldeko Android TV / Nginx Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "jatetxea-kds-tv",
        Fluxua: "Sukaldeko hormako telebistan plateren prestaketa egoerak erakusten ditu. Nginx zerbitzariak HTML5/JS interfaze arina zerbitzatzen dio Android TV Box-ari.",
        Segurtasuna: "Irakurketa soileko interfazea (Read-Only KDS). LAN barruko IPei soilik baimendua.",
        Protokoloa: "HTTP (Nginx Alpine)",
        HealthCheck: "GET http://localhost:8086",
        AppUrl: "http://localhost:8086",
        AppLauncherId: "kds_tv"
    ),
    new ServiceDefinition(
        Id: "odoo",
        Izena: "1T Jatetxea Odoo 17 ERP",
        Mota: "Enpresa Kudeaketa / HR ERP",
        Host: "127.0.0.1",
        Port: 8070,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "jatetxea-odoo",
        Fluxua: "1T Jatetxearen ERP instantzia ofiziala Docker bidez hedatua (Portu 8070). Langileen kudeaketa osoa, fitxaketak, bajak eta kontratuak zentralizatzen ditu PostgreSQL laguntzailearekin.",
        Segurtasuna: "Odoo Erabiltzaile eta Rol hierarkia (RBAC). Sesio kudeaketa sendoa (Cookie HttpOnly + Secure).",
        Protokoloa: "HTTP / Werkzeug Python 3.11",
        HealthCheck: "GET http://localhost:8070/web/login",
        AppUrl: "http://localhost:8070",
        AppLauncherId: "odoo"
    ),
    new ServiceDefinition(
        Id: "postgres",
        Izena: "PostgreSQL Odoo DB",
        Mota: "Datu-Base Erlazionalea",
        Host: "127.0.0.1",
        Port: 5432,
        Makina: "Erronka-WinServer2025 / Docker Portatila",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: "db-odoo",
        Fluxua: "Odoo 17 ERP-aren transakzio eta taula guztiak gordetzen ditu (erabiltzaileak, HR, asistentziak).",
        Segurtasuna: "pg_hba.conf bidez Docker barneko sareari soilik baimendua. Kanpoko sarbide zuzena mugatua.",
        Protokoloa: "PostgreSQL Wire Protocol (TCP 5432)",
        HealthCheck: "TCP Port 5432",
        AppUrl: "http://localhost:8082/?pgsql=db-odoo&username=odoo&db=jatetxea_odoo",
        AppLauncherId: "adminer"
    ),
    new ServiceDefinition(
        Id: "opnsense_web",
        Izena: "OPNsense WebGUI",
        Mota: "Suebakiaren Kudeaketa",
        Host: "127.0.0.1",
        Port: 8443,
        Makina: "Erronka-OPNsense (Appliance)",
        Gunea: "Kudeaketa / Gateway",
        Vlan: "VLAN 99 / LAN",
        DockerService: null,
        Fluxua: "Suebakiaren arauak, VLAN trunking-a, NAT bideraketak eta Zero-Trust trafikoa kudeatzeko interfaze administratiboa.",
        Segurtasuna: "HTTPS enkriptatua (TLS 1.3). Bi faktoreko autentifikazioa (2FA) eta brute-force blokeoa.",
        Protokoloa: "HTTPS (Lighttpd / PHP)",
        HealthCheck: "TCP Port 8443",
        AppUrl: "http://127.0.0.1:8443/",
        AppLauncherId: "opnsense_web"
    ),
    new ServiceDefinition(
        Id: "winserver_rdp",
        Izena: "WinServer2025 RDP",
        Mota: "Urruneko Mahaigaina",
        Host: "127.0.0.1",
        Port: 3391,
        Makina: "Erronka-WinServer2025",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: null,
        Fluxua: "Windows Server 2025 zerbitzariaren mahaigainera sartzeko administrazio konexioa (RDP).",
        Segurtasuna: "Network Level Authentication (NLA) aktibatuta. Portu ez-estandarra (3391) eskaneatze automatikoak ekiditeko.",
        Protokoloa: "RDP (Remote Desktop Protocol / TLS)",
        HealthCheck: "TCP Port 3391"
    ),
    new ServiceDefinition(
        Id: "ubuntu_ssh",
        Izena: "Ubuntu DMZ SSH",
        Mota: "Linux Urruneko Kontsola",
        Host: "127.0.0.1",
        Port: 2230,
        Makina: "Erronka-Ubuntu (DMZ)",
        Gunea: "DMZ Publikoa",
        Vlan: "VLAN 20",
        DockerService: null,
        Fluxua: "Apache eta DMZ zerbitzariaren terminalera sartzeko urruneko konexio segurua.",
        Segurtasuna: "SSH v2 protokoloa. Gako publiko/pribatu bidezko autentifikazio gomendatua. Root sarbide zuzena desgaitua.",
        Protokoloa: "SSH-2.0 (OpenSSH 9.x)",
        HealthCheck: "TCP Port 2230"
    ),
    new ServiceDefinition(
        Id: "opnsense_ssh",
        Izena: "OPNsense SSH",
        Mota: "Suebaki Urruneko Kontsola",
        Host: "127.0.0.1",
        Port: 2231,
        Makina: "Erronka-OPNsense",
        Gunea: "Kudeaketa / Gateway",
        Vlan: "VLAN 99",
        DockerService: null,
        Fluxua: "OPNsense BSD terminalera sarbide zuzena sare konfigurazio aurreratuak egiteko.",
        Segurtasuna: "Kudeaketa VLAN 99tik soilik baimendua ekoizpenean.",
        Protokoloa: "SSH-2.0 (OpenSSH FreeBSD)",
        HealthCheck: "TCP Port 2231"
    ),
    new ServiceDefinition(
        Id: "winserver_ssh",
        Izena: "WinServer SSH",
        Mota: "Windows Urruneko PowerShell",
        Host: "127.0.0.1",
        Port: 2232,
        Makina: "Erronka-WinServer2025",
        Gunea: "LAN Barnea",
        Vlan: "VLAN 10",
        DockerService: null,
        Fluxua: "PowerShell remoting eta OpenSSH zerbitzaria Windows Serverren.",
        Segurtasuna: "Active Directory kredentzialekin autentifikatua. Saio guztiak Windows Event Viewer-en erregistratuak.",
        Protokoloa: "SSH-2.0 (OpenSSH Windows)",
        HealthCheck: "TCP Port 2232"
    )
};

app.MapGet("/api/health/ports", async () =>
{
    var tasks = zerbitzuenKatalogoa.Select(async s =>
    {
        var (online, latency) = await TestPortWithLatencyAsync(s.Host, s.Port, 1000);
        bool? dbConnected = null;

        if (s.Id == "api" && online)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(800) };
                http.DefaultRequestHeaders.Add("X-App-Id", "admin_it");
                http.DefaultRequestHeaders.Add("X-App-Name", "Admin IT Zentrala (Portu 5000)");
                http.DefaultRequestHeaders.UserAgent.ParseAdd("Jatetxea.AdminZentrala/1.0");
                var healthRes = await http.GetAsync($"http://{s.Host}:{s.Port}/health");
                dbConnected = healthRes.IsSuccessStatusCode;
            }
            catch
            {
                dbConnected = false;
            }
        }

        string egoeraMezua = online
            ? ((s.Id == "api" && dbConnected == false) ? "API Martxan (DB Itzalita)" : "Martxan (ONLINE)")
            : "Itzalita / Ez dago erantzunik";

        return new
        {
            s.Id,
            s.Izena,
            s.Mota,
            Endpoint = $"{s.Host}:{s.Port}",
            s.Port,
            s.Makina,
            s.Gunea,
            s.Vlan,
            s.DockerService,
            s.AppUrl,
            s.AppLauncherId,
            s.Fluxua,
            s.Segurtasuna,
            s.Protokoloa,
            s.HealthCheck,
            Online = online,
            DbConnected = dbConnected,
            LatencyMs = latency,
            Egoera = egoeraMezua
        };
    });

    var results = await Task.WhenAll(tasks);
    return Results.Ok(results);
});

app.MapGet("/api/apps/status", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    using var http = httpClientFactory.CreateClient("AppHealth");
    http.DefaultRequestHeaders.Add("X-App-Id", "admin_it");
    http.DefaultRequestHeaders.Add("X-App-Name", "Admin IT Zentrala (Portu 5000)");
    bool apiOnline = false;
    bool mysqlOnline = false;
    bool virtualBox = IsVirtualBoxProfile();
    string apiRoot = virtualBox ? "http://127.0.0.1:5051" : "http://127.0.0.1:5050";

    try
    {
        using var response = await http.GetAsync($"{apiRoot}/health", cancellationToken);
        apiOnline = true;
        if (response.IsSuccessStatusCode)
        {
            using var health = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            mysqlOnline =
                health.RootElement.TryGetProperty("database", out var database) &&
                string.Equals(database.GetString(), "Connected", StringComparison.OrdinalIgnoreCase);
        }
    }
    catch (HttpRequestException)
    {
    }
    catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
    }
    catch (JsonException ex)
    {
        Console.Error.WriteLine($"API health erantzuna ezin izan da irakurri: {ex.Message}");
    }

    var mysqlPort = await TestPortWithLatencyAsync("127.0.0.1", 3308, 500);
    if (!apiOnline)
    {
        mysqlOnline = mysqlPort.Online;
    }

    var postgresTask = TestPortWithLatencyAsync("127.0.0.1", 5432, 500);
    var webTask = IsHttpEndpointRespondingAsync(http, virtualBox ? "http://127.0.0.1:8088/" : "http://127.0.0.1:8085/", cancellationToken);
    var kdsTask = IsHttpEndpointRespondingAsync(http, "http://127.0.0.1:8086/", cancellationToken);
    var odooTask = IsHttpEndpointRespondingAsync(http, "http://127.0.0.1:8070/web/login", cancellationToken);
    var chatTask = IsHttpEndpointRespondingAsync(http, "http://127.0.0.1:3001/socket.io/", cancellationToken);
    var phpMyAdminTask = IsHttpEndpointRespondingAsync(http, "http://127.0.0.1:8081/", cancellationToken);
    var adminerTask = IsHttpEndpointRespondingAsync(http, "http://127.0.0.1:8082/", cancellationToken);
    var opnsenseTask = TestPortWithLatencyAsync("127.0.0.1", 8443, 500);
    var adminMobileTask = IsAndroidPackageRunningAsync("eus.goierri.jatetxea.adminzentrala");

    if (apiOnline)
    {
        try
        {
            using var response = await http.GetAsync($"{apiRoot}/api/v1/aplikazioak-linean", cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                using var activity = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                if (activity.RootElement.TryGetProperty("aplikazioak", out var applications) &&
                    applications.ValueKind == JsonValueKind.Array)
                {
                    foreach (var application in applications.EnumerateArray())
                    {
                        if (application.TryGetProperty("aktiboDago", out var active) &&
                            active.ValueKind == JsonValueKind.True &&
                            application.TryGetProperty("id", out var id) &&
                            !string.IsNullOrWhiteSpace(id.GetString()))
                        {
                            azkenAppJarduera[id.GetString()!] = DateTimeOffset.UtcNow;
                        }
                    }
                }
            }
        }
        catch (HttpRequestException)
        {
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
        }
        catch (JsonException ex)
        {
            Console.Error.WriteLine($"Aplikazioen jarduera ezin izan da irakurri: {ex.Message}");
        }
    }

    var postgresPort = await postgresTask;
    var webOnline = await webTask;
    var kdsOnline = await kdsTask;
    var odooOnline = await odooTask;
    var chatOnline = await chatTask;
    var phpMyAdminOnline = await phpMyAdminTask;
    var adminerOnline = await adminerTask;
    var opnsenseOnline = (await opnsenseTask).Online;
    var adminMobileOnline = await adminMobileTask;

    bool HasRecentActivity(string id) =>
        azkenAppJarduera.TryGetValue(id, out var seenAt) &&
        DateTimeOffset.UtcNow - seenAt <= TimeSpan.FromSeconds(35);

    object BuildStatus(string id, string name, bool running, bool extraDependencyOnline, string extraDependency)
    {
        bool healthy = apiOnline && mysqlOnline && extraDependencyOnline;
        string state = !running ? "offline" : healthy ? "healthy" : "degraded";
        string message = !running
            ? "Itzalita edo azken 35 segundoetan hauteman gabe"
            : healthy
                ? "Martxan · APIa eta datu-basea ondo"
                : $"Martxan, baina {(!apiOnline ? "APIa" : !mysqlOnline ? "MySQL datu-basea" : extraDependency)} ez dabil";

        return new
        {
            id,
            name,
            online = running,
            state,
            message,
            apiOnline,
            databaseOnline = mysqlOnline,
            checkedAt = DateTimeOffset.UtcNow
        };
    }

    var statuses = new[]
    {
        BuildStatus("csharp_tpv", "C# TPV Areto & Kutxazaina", HasRecentActivity("csharp_tpv"), true, ""),
        BuildStatus("javafx_kds", "JavaFX Sukaldea, Barra & Biltegia",
            HasRecentActivity("desktop_sukaldea_kds") || HasRecentActivity("desktop_barra_bds") ||
            HasRecentActivity("desktop_biltegia_stock"), true, ""),
        BuildStatus("kudeaketa_desktop_java", "Jatetxeko Kudeaketa (JavaFX)", HasRecentActivity("kudeaketa_desktop_java"), true, ""),
        BuildStatus("web_php", "Web PHP Frontend Publikoa", webOnline, true, ""),
        BuildStatus("zerbitzaria_android", "Android Zerbitzaria (Komandera)", HasRecentActivity("zerbitzaria_android"), true, ""),
        BuildStatus("android_tv", "Android TV Sukaldea KDS", HasRecentActivity("android_tv"), true, ""),
        BuildStatus("kds_tv", "Sukaldea KDS TV", kdsOnline, true, ""),
        BuildStatus("odoo", "Odoo 17 ERP", odooOnline, postgresPort.Online, "PostgreSQL"),
        BuildStatus("api", "REST API", apiOnline, true, ""),
        BuildStatus("chat", "Barne Txat Zerbitzaria", chatOnline, true, ""),
        BuildStatus("phpmyadmin", "phpMyAdmin", phpMyAdminOnline, true, ""),
        BuildStatus("adminer", "Adminer PostgreSQL", adminerOnline, postgresPort.Online, "PostgreSQL"),
        BuildStatus("opnsense_web", "OPNsense WebGUI", opnsenseOnline, true, ""),
        BuildStatus("admin_mobile", "1T IT Kontrol Mugikorra", adminMobileOnline, true, "")
    };

    return Results.Ok(new
    {
        checkedAt = DateTimeOffset.UtcNow,
        apiOnline,
        databaseOnline = mysqlOnline,
        applications = statuses
    });
});

// Zerbitzu zehatz baten xehetasun osoak eskuratzeko
app.MapGet("/api/services/{id}", async (string id) =>
{
    var s = zerbitzuenKatalogoa.FirstOrDefault(x => x.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    if (s == null) return Results.NotFound(new { Message = "Zerbitzua ez da aurkitu." });

    var (online, latency) = await TestPortWithLatencyAsync(s.Host, s.Port, 1000);

    return Results.Ok(new
    {
        s.Id,
        s.Izena,
        s.Mota,
        Endpoint = $"{s.Host}:{s.Port}",
        s.Port,
        s.Makina,
        s.Gunea,
        s.Vlan,
        s.DockerService,
        s.AppUrl,
        s.AppLauncherId,
        s.Fluxua,
        s.Segurtasuna,
        s.Protokoloa,
        s.HealthCheck,
        Online = online,
        LatencyMs = latency,
        Egoera = online ? "ONLINE" : "OFFLINE"
    });
});

// ---------------------------------------------------------------------------
// 5. SARE PROFILAK (WIFI ZENTRALITA - SWITCH-ENV ETA AUTO-DETEKZIOA)
// ---------------------------------------------------------------------------
app.MapGet("/api/env/current", async () =>
{
    var (ssid, ip) = await DetectCurrentNetworkAsync();
    string activeProfile = "etxean";
    var profilesDict = new Dictionary<string, object>();

    if (File.Exists(envJsonPath))
    {
        try
        {
            var json = await File.ReadAllTextAsync(envJsonPath);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("active_profile", out var ap))
            {
                activeProfile = ap.GetString() ?? "etxean";
            }
            if (doc.RootElement.TryGetProperty("profiles", out var prfs))
            {
                foreach (var prop in prfs.EnumerateObject())
                {
                    profilesDict[prop.Name] = JsonSerializer.Deserialize<object>(prop.Value.GetRawText())!;
                }
            }
        }
        catch { }
    }

    if (activeProfile == "vbox_erronka")
    {
        return Results.Ok(new
        {
            ActiveProfile = activeProfile,
            DetectedSsid = string.IsNullOrEmpty(ssid) ? "Kablez / Ezezaguna" : ssid,
            DetectedIp = string.IsNullOrEmpty(ip) ? "127.0.0.1" : ip,
            MatchedProfile = activeProfile,
            AutoDetected = false,
            Profiles = profilesDict
        });
    }

    // Auto-detekzio dinamikoa: bilatu profil bat SSID edo IParen arabera
    string? matchedProfile = null;
    if (!string.IsNullOrEmpty(ssid))
    {
        foreach (var kvp in profilesDict)
        {
            try
            {
                using var pdoc = JsonDocument.Parse(JsonSerializer.Serialize(kvp.Value));
                if (pdoc.RootElement.TryGetProperty("wifi_ssid", out var w))
                {
                    var wStr = w.GetString();
                    if (!string.IsNullOrEmpty(wStr) && (string.Equals(wStr, ssid, StringComparison.OrdinalIgnoreCase) || ssid.Contains(wStr, StringComparison.OrdinalIgnoreCase) || wStr.Contains(ssid, StringComparison.OrdinalIgnoreCase)))
                    {
                        matchedProfile = kvp.Key;
                        break;
                    }
                }
            }
            catch { }
        }

        if (matchedProfile == null)
        {
            if (ssid.Contains("ASUS", StringComparison.OrdinalIgnoreCase) ||
                ssid.Contains("INN-WPRIVATE", StringComparison.OrdinalIgnoreCase) ||
                ssid.Contains("innovatek", StringComparison.OrdinalIgnoreCase))
            {
                matchedProfile = "innovatek";
            }
            else if (ssid.Contains("euskaltel", StringComparison.OrdinalIgnoreCase) ||
                ssid.Contains("urite", StringComparison.OrdinalIgnoreCase) ||
                ssid.Contains("etxeko", StringComparison.OrdinalIgnoreCase))
            {
                matchedProfile = "etxean";
            }
            else if (ssid.Contains("MIWIFI", StringComparison.OrdinalIgnoreCase))
            {
                matchedProfile = "tolosako_etxea";
            }
            else if (ssid.Contains("Goierri", StringComparison.OrdinalIgnoreCase))
            {
                matchedProfile = "eskola";
            }
        }
    }

    if (matchedProfile == null && !string.IsNullOrEmpty(ip))
    {
        if (ip.StartsWith("192.168.5.") || (ip.StartsWith("192.168.1.") && !string.IsNullOrEmpty(ssid) && ssid.Contains("ASUS", StringComparison.OrdinalIgnoreCase))) matchedProfile = "innovatek";
        else if (ip.StartsWith("192.168.1.")) matchedProfile = "etxean";
        else if (ip.StartsWith("10.0.") || ip.StartsWith("172.")) matchedProfile = "eskola";
        else if (ip.StartsWith("192.168.10.")) matchedProfile = "vbox_erronka";
        else if (ip == "127.0.0.1") matchedProfile = "localhost";
    }

    matchedProfile ??= activeProfile;

    // Eguneratu matchedProfile-ren IP helbidea eta SSID automatikoki (salbu eta finkoa denean edo localhost/etxean)
    // GARRANTZITSUA: etxean profila ez zapaldu automatikoki, soilik bere SSID erreala (euskaltel_urite) denean
    if (!string.IsNullOrEmpty(matchedProfile) && !string.IsNullOrEmpty(ip) && ip != "127.0.0.1" && matchedProfile != "localhost" && matchedProfile != "vbox_erronka")
    {
        if (matchedProfile == "etxean" && !string.IsNullOrEmpty(ssid) && !ssid.Contains("euskaltel", StringComparison.OrdinalIgnoreCase) && !ssid.Contains("urite", StringComparison.OrdinalIgnoreCase))
        {
            // Ez eguneratu etxean profila beste wifi baten gaudenean
        }
        else
        {
            try
            {
                if (File.Exists(envJsonPath))
                {
                    var curJson = await File.ReadAllTextAsync(envJsonPath);
                    using var doc = JsonDocument.Parse(curJson);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("profiles", out var prfs) && prfs.TryGetProperty(matchedProfile, out var profObj))
                    {
                        var currentHost = profObj.TryGetProperty("api_host", out var h) ? h.GetString() : "";
                        var currentSsid = profObj.TryGetProperty("wifi_ssid", out var s) ? s.GetString() : "";
                        if (currentHost != ip || (!string.IsNullOrEmpty(ssid) && currentSsid != ssid))
                        {
                            var dict = new Dictionary<string, object>();
                            dict["active_profile"] = matchedProfile;
                            var prfsCopy = new Dictionary<string, object>();
                            foreach (var prop in prfs.EnumerateObject())
                            {
                                if (prop.Name == matchedProfile)
                                {
                                    var pMap = JsonSerializer.Deserialize<Dictionary<string, object>>(prop.Value.GetRawText()) ?? new();
                                    pMap["api_host"] = ip;
                                    pMap["api_port"] = 5050;
                                    pMap["api_base_url"] = $"http://{ip}:5050/api/v1";
                                    pMap["web_url"] = $"http://{ip}:8085";
                                    pMap["chat_url"] = $"http://{ip}:3001";
                                    pMap["odoo_url"] = $"http://{ip}:8070";
                                    pMap["tv_kds_url"] = $"http://{ip}:8086";
                                    if (!string.IsNullOrEmpty(ssid)) pMap["wifi_ssid"] = ssid;
                                    prfsCopy[prop.Name] = pMap;
                                }
                                else
                                {
                                    prfsCopy[prop.Name] = JsonSerializer.Deserialize<object>(prop.Value.GetRawText())!;
                                }
                            }
                            dict["profiles"] = prfsCopy;
                            await File.WriteAllTextAsync(envJsonPath, JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true }));
                            profilesDict = prfsCopy;
                        }
                    }
                }
            }
            catch { }
        }
    }

    // Auto-detekzioak automatikoki aktibatu behar du profila
    if (!string.IsNullOrEmpty(matchedProfile) && matchedProfile != activeProfile)
    {
        activeProfile = matchedProfile;
        try
        {
            if (File.Exists(envJsonPath))
            {
                var curJson = await File.ReadAllTextAsync(envJsonPath);
                using var doc = JsonDocument.Parse(curJson);
                var root = doc.RootElement;
                var dict = new Dictionary<string, object>();
                dict["active_profile"] = activeProfile;
                if (root.TryGetProperty("profiles", out var prfs))
                {
                    dict["profiles"] = JsonSerializer.Deserialize<object>(prfs.GetRawText())!;
                }
                await File.WriteAllTextAsync(envJsonPath, JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true }));
            }
            string scriptPath = Path.Combine(dockerDir, "scripts", "switch-env.ps1");
            if (File.Exists(scriptPath))
            {
                _ = Task.Run(() => RunCommandAsync("powershell", $"-ExecutionPolicy Bypass -File \"{scriptPath}\" -Profile {activeProfile}", dockerDir));
            }
        }
        catch { }
    }

    return Results.Ok(new
    {
        ActiveProfile = activeProfile,
        DetectedSsid = string.IsNullOrEmpty(ssid) ? "Kablez / Ezezaguna" : ssid,
        DetectedIp = string.IsNullOrEmpty(ip) ? "127.0.0.1" : ip,
        MatchedProfile = matchedProfile,
        AutoDetected = true,
        Profiles = profilesDict
    });
});

app.MapGet("/api/env/list", async () =>
{
    if (File.Exists(envJsonPath))
    {
        try
        {
            var json = await File.ReadAllTextAsync(envJsonPath);
            using var doc = JsonDocument.Parse(json);
            var list = new List<object>();
            if (doc.RootElement.TryGetProperty("profiles", out var prfs))
            {
                foreach (var prop in prfs.EnumerateObject())
                {
                    var val = prop.Value;
                    list.Add(new
                    {
                        Id = prop.Name,
                        Deskribapena = val.TryGetProperty("deskribapena", out var d) ? d.GetString() : prop.Name,
                        WifiSsid = val.TryGetProperty("wifi_ssid", out var w) ? w.GetString() : "",
                        ApiHost = val.TryGetProperty("api_host", out var h) ? h.GetString() : "127.0.0.1",
                        ApiUrl = val.TryGetProperty("api_base_url", out var u) ? u.GetString() : $"http://{h}:5050/api/v1"
                    });
                }
            }
            return Results.Ok(list);
        }
        catch { }
    }

    return Results.Ok(new[]
    {
        new { Id = "localhost",       Deskribapena = "Tokiko Garapena (127.0.0.1)",     WifiSsid = "",              ApiHost = "127.0.0.1",     ApiUrl = "http://localhost:5050/api/v1" },
        new { Id = "etxean",          Deskribapena = "Etxeko WiFi Lokala (euskaltel_urite)", WifiSsid = "euskaltel_urite", ApiHost = "192.168.1.129", ApiUrl = "http://192.168.1.129:5050/api/v1" },
        new { Id = "tolosako_etxea",  Deskribapena = "Tolosako Etxeko WiFi Sarea",     WifiSsid = "MIWIFI_dc7U",   ApiHost = "192.168.1.166", ApiUrl = "http://192.168.1.166:5050/api/v1" },
        new { Id = "eskola",          Deskribapena = "Goierri Eskolako Laborategia",   WifiSsid = "Goierri_Ikasleak", ApiHost = "10.0.0.50",   ApiUrl = "http://10.0.0.50:5050/api/v1" },
        new { Id = "vbox_erronka",    Deskribapena = "VirtualBox DMZ/LAN Barnea",       WifiSsid = "",              ApiHost = "192.168.10.10", ApiUrl = "http://192.168.10.10:5050/api/v1" }
    });
});

app.MapPost("/api/env/switch/{envId}", async (string envId, HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    LogAction(user, "SWITCH_ENV", $"Sare ingurunea aldatzen: {envId}");

    // environments.json eguneratu
    if (File.Exists(envJsonPath))
    {
        try
        {
            var json = await File.ReadAllTextAsync(envJsonPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var dict = new Dictionary<string, object>();
            dict["active_profile"] = envId;

            if (root.TryGetProperty("profiles", out var prfs))
            {
                dict["profiles"] = JsonSerializer.Deserialize<object>(prfs.GetRawText())!;
            }
            await File.WriteAllTextAsync(envJsonPath, JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    string scriptPath = Path.Combine(dockerDir, "scripts", "switch-env.ps1");
    if (File.Exists(scriptPath))
    {
        var outText = await RunCommandAsync("powershell", $"-ExecutionPolicy Bypass -File \"{scriptPath}\" -Profile {envId}", dockerDir);
        return Results.Ok(new { Success = true, Output = outText, Environment = envId });
    }

    return Results.Ok(new { Success = true, Output = $"Profila {envId} hautatu da.", Environment = envId });
});

// WIFI / SARE PROFIL BERRIA GEHITU
app.MapPost("/api/env/add", async (HttpContext ctx) =>
{
    string user = ctx.Request.Headers["X-Admin-User"].FirstOrDefault() ?? "Admin";
    using var reader = new StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();

    try
    {
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        string id = root.GetProperty("id").GetString()?.Trim().ToLowerInvariant() ?? "";
        string deskribapena = root.GetProperty("deskribapena").GetString()?.Trim() ?? id;
        string wifiSsid = root.TryGetProperty("wifi_ssid", out var ws) ? ws.GetString()?.Trim() ?? "" : "";
        string apiHost = root.GetProperty("api_host").GetString()?.Trim() ?? "127.0.0.1";
        int apiPort = root.TryGetProperty("api_port", out var ap) ? ap.GetInt32() : 5000;

        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(apiHost))
        {
            return Results.BadRequest(new { Success = false, Message = "Id eta API Host derrigorrezkoak dira." });
        }

        LogAction(user, "ADD_ENV_PROFILE", $"Profil berria gehitu da: {id} ({deskribapena}) - Host: {apiHost}");

        // environments.json irakurri eta eguneratu
        var dataDict = new Dictionary<string, object>();
        var profilesMap = new Dictionary<string, object>();

        if (File.Exists(envJsonPath))
        {
            var oldJson = await File.ReadAllTextAsync(envJsonPath);
            using var oldDoc = JsonDocument.Parse(oldJson);
            if (oldDoc.RootElement.TryGetProperty("active_profile", out var act))
            {
                dataDict["active_profile"] = act.GetString() ?? id;
            }
            if (oldDoc.RootElement.TryGetProperty("profiles", out var prfs))
            {
                foreach (var p in prfs.EnumerateObject())
                {
                    profilesMap[p.Name] = JsonSerializer.Deserialize<object>(p.Value.GetRawText())!;
                }
            }
        }

        profilesMap[id] = new
        {
            deskribapena,
            wifi_ssid = wifiSsid,
            api_host = apiHost,
            api_port = apiPort,
            api_base_url = $"http://{apiHost}:{apiPort}/api/v1",
            web_url = $"http://{apiHost}:8085",
            chat_url = $"http://{apiHost}:3001",
            odoo_url = $"http://{apiHost}:8070",
            tv_kds_url = $"http://{apiHost}:8086"
        };

        dataDict["profiles"] = profilesMap;
        await File.WriteAllTextAsync(envJsonPath, JsonSerializer.Serialize(dataDict, new JsonSerializerOptions { WriteIndented = true }));

        return Results.Ok(new { Success = true, Message = $"Profil berria '{id}' arrakastaz gorde da.", ProfileId = id });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Success = false, Message = ex.Message });
    }
});

// ---------------------------------------------------------------------------
// 6. ADARKADURA ETA TOPOLOGIA ZUHAITZA (TREE VIEW API)
// ---------------------------------------------------------------------------
app.MapGet("/api/services/tree", async () =>
{
    var tasks = zerbitzuenKatalogoa.Select(async s =>
    {
        var (online, latency) = await TestPortWithLatencyAsync(s.Host, s.Port, 1000);
        return new
        {
            s.Id,
            s.Izena,
            s.Mota,
            Endpoint = $"{s.Host}:{s.Port}",
            s.Port,
            s.Makina,
            s.Gunea,
            s.Vlan,
            s.DockerService,
            Online = online,
            LatencyMs = latency
        };
    });

    var liveServices = (await Task.WhenAll(tasks)).ToDictionary(x => x.Id);

    // 5 Mailako Arkitektura Hierarkikoa (Datu-baseak -> API -> Makinak -> OPNsense -> Bezeroak)
    var tree = new
    {
        Tiers = new[]
        {
            new
            {
                TierNumber = 1,
                TierName = "1. MAILA: DATU-BASEAK (DATA STORAGE)",
                Description = "Datuak iraunkor mantentzen dituzten motorrak (LAN barnean isolatuta)",
                Color = "sky",
                Nodes = new object[]
                {
                    new { Id = "mysql", Name = "MySQL 8.0 (jatetxea_db)", Host = "WinServer2025 (LAN)", Port = 3308, Live = liveServices.GetValueOrDefault("mysql") },
                    new { Id = "postgres", Name = "PostgreSQL 15 (odoo_db)", Host = "WinServer2025 (LAN)", Port = 5432, Live = liveServices.GetValueOrDefault("postgres") }
                }
            },
            new
            {
                TierNumber = 2,
                TierName = "2. MAILA: BACKEND & NEGOZIO LOGIKA",
                Description = "Transakzioak, JWT segurtasuna eta mezu azkarrak bideratzen dituzten zerbitzuak",
                Color = "indigo",
                Nodes = new object[]
                {
                    new { Id = "api", Name = "ASP.NET Core REST API (.NET 10 - Portu 5050)", Host = "WinServer2025 (LAN)", Port = 5050, Live = liveServices.GetValueOrDefault("api"), ConnectsTo = new[] { "mysql" } },
                    new { Id = "chat", Name = "Barne Txat Zerbitzaria (Socket.IO)", Host = "WinServer2025 (LAN)", Port = 3001, Live = liveServices.GetValueOrDefault("chat"), ConnectsTo = new[] { "mysql" } }
                }
            },
            new
            {
                TierNumber = 3,
                TierName = "3. MAILA: ZERBITZARIAK & MAKINA BIRTUALEAK",
                Description = "Sistema eragileak eta ingurune segmentatuak (Active Directory, Web, ERP)",
                Color = "purple",
                Nodes = new object[]
                {
                    new { Id = "winserver", Name = "Erronka-WinServer2025 (LAN · 192.168.10.10)", Host = "LAN Gunea", Port = 3391, Live = (object?)liveServices.GetValueOrDefault("winserver_rdp"), SubServices = "AD, DNS, DHCP, MySQL, .NET API", ConnectsTo = Array.Empty<string>() },
                    new { Id = "ubuntu", Name = "Erronka-Ubuntu (DMZ · 192.168.20.10)", Host = "DMZ Gunea", Port = 2230, Live = (object?)liveServices.GetValueOrDefault("ubuntu_ssh"), SubServices = "Apache 2.4, PHP 8.4", ConnectsTo = Array.Empty<string>() },
                    new { Id = "odoo", Name = "1T Jatetxea Odoo 17 ERP (Portu 8070)", Host = "WinServer2025 (LAN)", Port = 8070, Live = (object?)liveServices.GetValueOrDefault("odoo"), SubServices = "HR, Fitxaketak, Bajak, Kontratuak", ConnectsTo = new[] { "postgres" } },
                    new { Id = "kds_tv", Name = "Sukaldeko KDS TV (Android TV Box)", Host = "Sukaldea (LAN)", Port = 8086, Live = (object?)liveServices.GetValueOrDefault("kds_tv"), SubServices = "Nginx HTML5 KDS", ConnectsTo = new[] { "api" } }
                }
            },
            new
            {
                TierNumber = 4,
                TierName = "4. MAILA: SUEBAKIA, ROUTERRA & SEGURTASUNA",
                Description = "OPNsense Router-on-a-Stick eta Cisco Catalyst 2960 Trunk 802.1Q (Zero-Trust)",
                Color = "rose",
                Nodes = new object[]
                {
                    new { Id = "opnsense", Name = "Erronka-OPNsense Firewall (Router-on-a-Stick)", Host = "Gateway 192.168.10.1", Port = 8443, Live = (object?)liveServices.GetValueOrDefault("opnsense_web"), Rules = "WAN -> DMZ (80/443 Pass), DMZ -> LAN (5000 Pass), DMZ -> DB (Block)" },
                    new { Id = "cisco_switch", Name = "Cisco Catalyst 2960 Kommutadorea", Host = "SVI 192.168.99.2", Port = 22, Live = (object?)new { Online = true, LatencyMs = 1 }, Rules = "VLAN 10 (LAN), VLAN 20 (DMZ), VLAN 30 (WiFi), VLAN 99 (Mgmt)" }
                }
            },
            new
            {
                TierNumber = 5,
                TierName = "5. MAILA: BEZERO APLIKAZIOAK & KANPOKO PUNTUAK",
                Description = "Langile eta bezeroen gailuak (Mahaiak, Kutxak, Sukaldea eta Karta Digitala)",
                Color = "emerald",
                Nodes = new object[]
                {
                    new { Id = "web_bezeroa", Name = "Web Publikoa / Karta (PHP 8.4)", Host = "DMZ (Port 8085)", Port = 8085, Live = (object?)liveServices.GetValueOrDefault("web"), ConnectsTo = new[] { "opnsense", "api" } },
                    new { Id = "tpv_csharp", Name = "Desktop TPV Kutxa (C# WinForms)", Host = "Barra (VLAN 10)", Port = 5000, Live = (object?)new { Online = true, LatencyMs = 1 }, ConnectsTo = new[] { "api" } },
                    new { Id = "javafx_kds", Name = "Sukaldea / Barra / Biltegia (JavaFX)", Host = "Sukaldea (VLAN 10)", Port = 5000, Live = (object?)new { Online = true, LatencyMs = 1 }, ConnectsTo = new[] { "api" } },
                    new { Id = "mobile_zerbitzaria", Name = "Mobile Zerbitzaria (Flutter PDA)", Host = "WiFi Langileak (VLAN 10)", Port = 5000, Live = (object?)new { Online = true, LatencyMs = 3 }, ConnectsTo = new[] { "api" } },
                    new { Id = "mobile_bezeroa", Name = "Mobile Bezeroa (Flutter App)", Host = "WiFi Bezeroak (VLAN 30)", Port = 5000, Live = (object?)new { Online = true, LatencyMs = 3 }, ConnectsTo = new[] { "opnsense", "api" } }
                }
            }
        }
    };

    return Results.Ok(tree);
});

// ---------------------------------------------------------------------------
// 6. INGURUNE FISIKOA ETA INBENTARIOA
// ---------------------------------------------------------------------------
app.MapGet("/api/lab/overview", () =>
{
    return Results.Ok(new
    {
        Topologia = "Router-on-a-Stick (OPNsense + Cisco Catalyst 2960 Trunk 802.1Q)",
        Vlanak = new[]
        {
            new { Vlan = 10, Izena = "LAN_JATETXEA", Subnet = "192.168.10.0/24", Ekipoak = "WinServer2025 (10.10), TPV Kutxa (10.30), KDS Sukaldea (10.40), Inprimagailua (10.50)" },
            new { Vlan = 20, Izena = "DMZ_WEB",      Subnet = "192.168.20.0/24", Ekipoak = "Ubuntu Apache 2.4 / PHP 8.4 (20.10)" },
            new { Vlan = 30, Izena = "WIFI_BEZEROAK",Subnet = "192.168.30.0/24", Ekipoak = "Bezeroen Mugikorrak (Erreserbak, Karta digitala, Ordainketak)" },
            new { Vlan = 99, Izena = "KUDEAKETA",    Subnet = "192.168.99.0/24", Ekipoak = "Switch SVI (99.2), OPNsense Gateway (99.1), Admin PC (99.10)" }
        },
        Hardwareak = new[]
        {
            new { Gailua = "Cisco Catalyst 2960-X", Rola = "Kommutadore Kudeatua (Trunk 802.1Q, Port-Security, DHCP Snooping)" },
            new { Gailua = "OPNsense Mini PC",      Rola = "Suebaki / Router nagusia (Zero-Trust segmentazioa)" },
            new { Gailua = "WiFi Access Point",     Rola = "Multi-SSID (Langileak VLAN 10, Bezeroak VLAN 30)" },
            new { Gailua = "TPV Kutxa + Printer",   Rola = "Windows 11 + 80mm ESC/POS Ticket Inprimagailu Termikoa" },
            new { Gailua = "Samsung PDA / Tableta", Rola = "Zerbitzarien eta Bezeroen Flutter aplikazioak (ADB)" }
        }
    });
});

app.MapPost("/api/lab/ping", async (HttpContext ctx) =>
{
    using var reader = new StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();
    using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(body) ? "{}" : body);
    string host = doc.RootElement.TryGetProperty("host", out var h) ? h.GetString() ?? "127.0.0.1" : "127.0.0.1";

    try
    {
        using var ping = new Ping();
        var reply = await ping.SendPingAsync(host, 1000);
        return Results.Ok(new
        {
            Host = host,
            Status = reply.Status.ToString(),
            RoundtripTime = reply.RoundtripTime,
            Success = reply.Status == IPStatus.Success
        });
    }
    catch (Exception ex)
    {
        return Results.Ok(new { Host = host, Success = false, Error = ex.Message });
    }
});

app.Run();

static void LaunchPowerShellScript(string ps1File, string workingDirectory)
{
    // PowerShell 7 (pwsh.exe) edo Windows PowerShell (powershell.exe) terminal leiho ikusgarrian ireki
    // 1. Aurkitu pwsh edo powershell exekutable errealak
    string[] pwshCandidates = new[]
    {
        @"C:\Program Files\PowerShell\7\pwsh.exe",
        @"C:\Program Files\PowerShell\7-preview\pwsh.exe",
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", "pwsh.exe"),
        "pwsh.exe",
        "powershell.exe"
    };
    string pwshExe = pwshCandidates.FirstOrDefault(File.Exists) ?? "powershell.exe";

    // 2. Windows 11n conhost bidez deitzeak kontsola-leiho independente bat sortzen du
    try
    {
        var psiConhost = new ProcessStartInfo
        {
            FileName = "conhost.exe",
            Arguments = $"\"{pwshExe}\" -NoExit -ExecutionPolicy Bypass -File \"{ps1File}\"",
            WorkingDirectory = workingDirectory,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        };
        Process.Start(psiConhost);
        return;
    }
    catch { }

    // 3. Fallback: cmd.exe /c start bidez leiho berria ireki
    try
    {
        var psiCmd = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c start \"1T Jatetxea - ASP.NET Core REST API\" \"{pwshExe}\" -NoExit -ExecutionPolicy Bypass -File \"{ps1File}\"",
            WorkingDirectory = workingDirectory,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        };
        Process.Start(psiCmd);
        return;
    }
    catch { }

    // 4. Azken fallback: powershell.exe konbentzionala conhost bidez
    try
    {
        var psiConhostLegacy = new ProcessStartInfo
        {
            FileName = "conhost.exe",
            Arguments = $"powershell.exe -NoExit -ExecutionPolicy Bypass -File \"{ps1File}\"",
            WorkingDirectory = workingDirectory,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        };
        Process.Start(psiConhostLegacy);
    }
    catch { }
}

// Laguntza-funtzioak
static void LaunchInteractiveProcess(string executableOrFile, string arguments, string workingDirectory)
{
    // 1. Zuzenean UseShellExecute bidez exekutatu (Windows Shell bidez)
    try
    {
        var psi = new ProcessStartInfo
        {
            FileName = executableOrFile,
            Arguments = arguments ?? "",
            WorkingDirectory = string.IsNullOrWhiteSpace(workingDirectory) ? Environment.CurrentDirectory : workingDirectory,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        };
        Process.Start(psi);
        return;
    }
    catch { }

    // 2. cmd.exe /c start bidez
    try
    {
        var psiBat = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c start \"\" /d \"{workingDirectory}\" \"{executableOrFile}\" {arguments}".Trim(),
            WorkingDirectory = workingDirectory,
            UseShellExecute = true,
            WindowStyle = ProcessWindowStyle.Normal
        };
        Process.Start(psiBat);
    }
    catch { }
}

static void OpenSystemBrowser(string url)
{
    try
    {
        Type? shellType = Type.GetTypeFromProgID("Shell.Application");
        if (shellType != null)
        {
            dynamic shell = Activator.CreateInstance(shellType)!;
            shell.ShellExecute(url, "", "", "open", 1);
            return;
        }
    }
    catch { }

    try
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c start \"\" \"{url}\"",
            CreateNoWindow = true,
            UseShellExecute = true
        });
    }
    catch
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch { }
    }
}

static async Task<(bool Success, string Output, string? Error)> RunLiveServiceCommandAsync(string args, string workingDir)
{
    var psi = new ProcessStartInfo
    {
        FileName = "plink.exe",
        Arguments = args,
        WorkingDirectory = Directory.Exists(workingDir) ? workingDir : Environment.CurrentDirectory,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    try
    {
        using var process = Process.Start(psi) ?? throw new InvalidOperationException("SSH prozesua ezin izan da abiarazi.");
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
            Console.Error.WriteLine("VM zerbitzuen SSH kontsultaren denbora agortu da.");
            return (false, "", "SSH kontsultaren denbora agortu da.");
        }

        string output = await outputTask;
        string errorOutput = await errorTask;
        if (process.ExitCode != 0)
        {
            Console.Error.WriteLine($"VM zerbitzuen SSH kontsultak huts egin du (exit {process.ExitCode}): {errorOutput}");
            return (false, "", $"SSH kontsultak huts egin du (exit {process.ExitCode}).");
        }
        return (true, output, null);
    }
    catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or IOException)
    {
        Console.Error.WriteLine($"VM zerbitzuen SSH kontsulta ezin izan da exekutatu: {ex.Message}");
        return (false, "", "SSH kontsulta ezin izan da exekutatu.");
    }
}

static async Task<string> RunCommandAsync(string fileName, string args, string workingDir)
{
    var psi = new ProcessStartInfo
    {
        FileName = fileName,
        Arguments = args,
        WorkingDirectory = Directory.Exists(workingDir) ? workingDir : Environment.CurrentDirectory,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
    };

    try
    {
        using var process = new Process { StartInfo = psi };
        process.Start();

        var outTask = process.StandardOutput.ReadToEndAsync();
        var errTask = process.StandardError.ReadToEndAsync();

        await Task.WhenAny(process.WaitForExitAsync(), Task.Delay(20000));

        string output = await outTask;
        string error = await errTask;

        return string.IsNullOrWhiteSpace(error) ? output : $"{output}\n[ERROREA]: {error}";
    }
    catch (Exception ex)
    {
        return $"[EXZEPZIOA]: {ex.Message}";
    }
}

static async Task<(bool Online, long LatencyMs)> TestPortWithLatencyAsync(string host, int port, int timeoutMs)
{
    var sw = Stopwatch.StartNew();
    try
    {
        using var client = new TcpClient();
        var connectTask = client.ConnectAsync(host, port);
        var timeoutTask = Task.Delay(timeoutMs);

        var completed = await Task.WhenAny(connectTask, timeoutTask);
        if (completed == connectTask && client.Connected)
        {
            sw.Stop();
            return (true, sw.ElapsedMilliseconds);
        }

        // Loopback bada (127.0.0.1), probatu IPv6 Loopback ([::1]) ere talka/Docker relay kasuetarako
        if (host == "127.0.0.1" || host == "localhost")
        {
            try
            {
                using var client6 = new TcpClient(System.Net.Sockets.AddressFamily.InterNetworkV6);
                var task6 = client6.ConnectAsync(System.Net.IPAddress.IPv6Loopback, port);
                var comp6 = await Task.WhenAny(task6, Task.Delay(timeoutMs));
                if (comp6 == task6 && client6.Connected)
                {
                    sw.Stop();
                    return (true, sw.ElapsedMilliseconds);
                }
            }
            catch { }
        }

        sw.Stop();
        return (false, 0);
    }
    catch
    {
        sw.Stop();
        return (false, 0);
    }
}

static async Task<bool> IsHttpEndpointRespondingAsync(
    HttpClient http,
    string url,
    CancellationToken cancellationToken)
{
    try
    {
        using var response = await http.GetAsync(url, cancellationToken);
        return true;
    }
    catch (HttpRequestException)
    {
        return false;
    }
    catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
        return false;
    }
}

static async Task<bool> IsAndroidPackageRunningAsync(string packageName)
{
    string adbPath = @"D:\Android\Sdk\platform-tools\adb.exe";
    if (!File.Exists(adbPath))
    {
        adbPath = "adb";
    }

    var startInfo = new ProcessStartInfo
    {
        FileName = adbPath,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };
    startInfo.ArgumentList.Add("shell");
    startInfo.ArgumentList.Add("pidof");
    startInfo.ArgumentList.Add("-s");
    startInfo.ArgumentList.Add(packageName);

    try
    {
        using var process = Process.Start(startInfo);
        if (process == null)
        {
            return false;
        }

        Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            return false;
        }

        return process.ExitCode == 0 && !string.IsNullOrWhiteSpace(await outputTask);
    }
    catch (Win32Exception ex)
    {
        Console.Error.WriteLine($"ADB ezin izan da exekutatu: {ex.Message}");
        return false;
    }
    catch (InvalidOperationException ex)
    {
        Console.Error.WriteLine($"Android aplikazioaren egoera ezin izan da egiaztatu: {ex.Message}");
        return false;
    }
}

static async Task<(string Ssid, string Ip)> DetectCurrentNetworkAsync()
{
    string ssid = "";
    string ip = "";
    try
    {
        var netshOut = await RunCommandAsync("netsh", "wlan show interfaces", ".");
        foreach (var line in netshOut.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("SSID") && !trimmed.StartsWith("SSID de BSSID"))
            {
                var parts = trimmed.Split(new[] { ':' }, 2);
                if (parts.Length > 1) ssid = parts[1].Trim();
            }
        }
    }
    catch { }

    try
    {
        var nics = NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                        n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        !n.Description.Contains("VirtualBox", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("Hyper-V", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("WSL", StringComparison.OrdinalIgnoreCase) &&
                        !n.Name.Contains("vEthernet", StringComparison.OrdinalIgnoreCase) &&
                        !n.Name.Contains("Virtual", StringComparison.OrdinalIgnoreCase) &&
                        !n.Name.Contains("Bluetooth", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(n => n.GetIPProperties().GatewayAddresses.Count > 0)
            .ThenByDescending(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || n.NetworkInterfaceType == NetworkInterfaceType.Ethernet);

        foreach (var nic in nics)
        {
            var ipProps = nic.GetIPProperties();
            var unicast = ipProps.UnicastAddresses
                .FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork &&
                                     !u.Address.ToString().StartsWith("169.254") &&
                                     !u.Address.ToString().StartsWith("127."));
            if (unicast != null)
            {
                ip = unicast.Address.ToString();
                break;
            }
        }
    }
    catch { }

    return (ssid, ip);
}

record AuditLogItem(string Time, string User, string Action, string Details);

record VmResourceUpdateRequest(int? CpuCap, int? MemoryMb, int? Cpus);

static class HostMemoryHelper
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

    public static object GetHostResources()
    {
        var mem = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        if (!GlobalMemoryStatusEx(ref mem))
        {
            return new
            {
                TotalRamGb = 0.0,
                UsedRamGb = 0.0,
                FreeRamGb = 0.0,
                RamPercent = 0,
                TotalCommitGb = 0.0,
                UsedCommitGb = 0.0,
                FreeCommitGb = 0.0,
                CommitPercent = 0,
                LogicalCores = Environment.ProcessorCount
            };
        }

        const double gb = 1024.0 * 1024.0 * 1024.0;
        double totalRam = mem.ullTotalPhys / gb;
        double freeRam = mem.ullAvailPhys / gb;
        double usedRam = Math.Max(0, totalRam - freeRam);
        int ramPct = totalRam > 0 ? (int)Math.Round((usedRam / totalRam) * 100.0) : 0;

        double totalCommit = mem.ullTotalPageFile / gb;
        double freeCommit = mem.ullAvailPageFile / gb;
        double usedCommit = Math.Max(0, totalCommit - freeCommit);
        int commitPct = totalCommit > 0 ? (int)Math.Round((usedCommit / totalCommit) * 100.0) : 0;

        return new
        {
            TotalRamGb = Math.Round(totalRam, 2),
            UsedRamGb = Math.Round(usedRam, 2),
            FreeRamGb = Math.Round(freeRam, 2),
            RamPercent = ramPct,
            TotalCommitGb = Math.Round(totalCommit, 2),
            UsedCommitGb = Math.Round(usedCommit, 2),
            FreeCommitGb = Math.Round(freeCommit, 2),
            CommitPercent = commitPct,
            LogicalCores = Environment.ProcessorCount
        };
    }
}

record ServiceDefinition(
    string Id,
    string Izena,
    string Mota,
    string Host,
    int Port,
    string Makina,
    string Gunea,
    string Vlan,
    string? DockerService,
    string Fluxua,
    string Segurtasuna,
    string Protokoloa,
    string HealthCheck,
    string? AppUrl = null,
    string? AppLauncherId = null
);
