# 2. Mugarria — Egoeraren eta Dokumentazioaren Azterketa

> **Azterketa-data:** 2026-12-02  
> **Oinarrizko dokumentua:** [2_mugarria.png](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/2_mugarria.png)  
> **Helburua:** 2. Mugarrian eskatzen diren 8 puntuak sistema osoan (kodea, zerbitzari fisikoak, makina birtualak eta dokumentazioa) betetzen diren egiaztatzea, eta falta diren xehetasunak identifikatzea.

---

## Laburpen Exekutiboa

Orokorrean, **2. Mugarriko 8 puntuetatik 7 guztiz beteta daude (7/8 ✅) eta 1 partzialki beteta (1/8 ⚠️)** — ez dago hutsik dagoen punturik (`0/8 ❌`).

| # | Egin beharreko lana | Modulua - Irakaslea | Egoera | Laburpena / Falta dena |
| :-: | :--- | :--- | :-: | :--- |
| **1** | Enpresan erabiliko den Odoo moduluaren aukeraketa | EKS - Ander | ✅ **Beteta** | `Employees / HR` (`hr`, `hr_contract`, `hr_attendance`, `hr_holidays` + `jatetxea_hr`) dokumentazio teknikoan (`.md` + `.pdf`) argi adierazita. |
| **2** | Gerente aplikazioan erabiltzaileak kudeatzeko aukera (TPV login kontrola) | IG - Ander | ✅ **Beteta** | `admin_desktop_java`-k langileak sortu/editatu/aktibatu/desaktibatu egiten ditu, eta TPV C#-k aktibatutako langileei bakarrik uzten die saioa hasten. |
| **3** | Aplikazioen diseinu sistema sortuta eta PDF-an entregatuta | IG - Ander | ✅ **Beteta** | `T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf` (eta `.docx`) + Figma v2.0 fitxategiak sortuta. |
| **4** | Mugikorreko TPV aplikazioa martxan jarri (Login DBaren kontra) | MP - Joseba | ✅ **Beteta** | `zerbitzaria_komandera_android` (Kotlin + Jetpack Compose) martxan eta gailu fisikoan (Samsung SM-A376B) egiaztatuta API/DBaren kontra. |
| **5** | Txat Aplikazioa 1.0 (TPV-ak eta tabletak txat-a izatea) | PZP - Joseba | ⚠️ **Partziala** | TPV C#-k (`TxataForm.cs`) eta Gerente JavaFX-k (`TxataKontrolagailua.java`) txata badute, **baina Android tablet/mugikorreko app-ak EZ dauka txat pantailarik**. |
| **6** | LINUX zerbitzaria: APACHE, API, PHP Admin / WorkBench (MiniPC + VBox) | SI - Estebe | ✅ **Beteta** | MiniPC fisikoan (`1taldea-dmz`) eta VM-an (`Erronka-Ubuntu`) Apache (`:80`), API (`:5050`) eta **phpMyAdmin (`:8081`, `PMA_HOST=192.168.10.5`)** muntatuta eta aktibo. |
| **7** | WIN2025 Server: MySQL, DHCP, DNS, AD, Web, DB, erabiltzaileak/taldeak/GPO (MiniPC + VBox) | SI - Estebe | ✅ **Beteta** | Bai MiniPC fisikoan (`WIN-U1CN1H8S33S`, `192.168.10.5`) bai VM-an (`Erronka-WinServer2025`, `192.168.10.5`) zerbitzu guztiak aktibo (DHCP `10–254`, 6 OU, 7 talde, 15 langile, 3 GPO, SMB ABE, IIS, MySQL 8.4). |
| **8** | Ekipo guztietan: Update (eguneratuta) + Antivirus | Z - Estebe | ✅ **Beteta** | WinServer 2025 fisiko/VM (Defender), Ubuntu DMZ fisiko/VM (`apt upgrade` + ClamAV aktibo) eta Win11 Pro VM (Defender) eguneratuta eta babestuta. |

---

## Puntu Bakoitzaren Azterketa Xehatua

### 1. Zuen enpresan erabiliko duzuen Moduluaren aukeraketa (`EKS - Ander`)
- **Entregatu beharrekoa:** Entregatutako dokumentazio teknikoan aukeratutako modulua zein den adieraztea (talde desberdinen artean errepikatu gabe).
- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - [ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/enpresa_kudeaketa_sistemak/ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.md) eta [ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/enpresa_kudeaketa_sistemak/ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.pdf) dokumentuetan argi zehazten da 1. Taldeak **Odoo 17 Community — Langileak (`Employees / HR`)** modulua (`hr`, `hr_contract`, `hr_attendance`, `hr_holidays` + `jatetxea_hr` modulu pertsonalizatua) aukeratu duela.

---

### 2. Gerente aplikazioan erabiltzaileak kudeatzeko aukera (`IG - Ander`)
- **Entregatu beharrekoa:** Aurkeztea aplikazioan erabiltzaileak kudeatu daitezkeela eta horren arabera TPVan logina egin dezaketela edo ez.
- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - **Gerente JavaFX:** [LangileakKontrolagailua.java](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/admin_desktop_java/admin_desktop_java/src/main/java/eus/goierri/jatetxea/admin/controller/LangileakKontrolagailua.java) eta [ApiBezeroa.java](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/admin_desktop_java/admin_desktop_java/src/main/java/eus/goierri/jatetxea/admin/api/ApiBezeroa.java) fitxategiek langileak sortu, editatu, aktibatu/desaktibatu eta txata aktibatu/desaktibatzeko aukera osoa dute.
  - **REST API + TPV C#:** [LangileakController.cs](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/backend_rest_api_csharp/Controllers/LangileakController.cs) eta [LoginForm.cs](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/desktop_tpv_csharp/Forms/Login/LoginForm.cs) fitxategiek `aktibo` egoera balidatzen dute; gerenteak langile bat desaktibatzen badu, TPV-an ezin du saiorik hasi.
  - Fluxu osoa [interfaze_garapena_txostena.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/interfaze_garapena/interfaze_garapena_txostena.md) (5. eta 6. atalak) dokumentuan jasota dago.

---

### 3. Aplikazioen diseinu sistema sortuta egon behar da (`IG - Ander`)
- **Entregatu beharrekoa:** Aplikazioen diseinu sistema **PDF dokumentu batean** entregatuta.
- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - [T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/komunak/desktop_javafx_core/UI_UX_diseinua_koloreak_figma/T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf) (eta iturburu `.docx` fitxategia) sortuta daude, *Warm Hospitality v2.0* kolore-paleta, tipografia, osagai eta neurriekin.
  - Horrez gain, Figma fitxategiak (`Smartphone UI v2.0`, `Tablet POS v2.0`, `TPV C#`) eta [interfaze_garapena_txostena.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/interfaze_garapena/interfaze_garapena_txostena.md) (1. atala) prest daude.

---

### 4. Mugikorreko TPV aplikazioa martxan jarri (`MP - Joseba`)
- **Entregatu beharrekoa:** Aurkeztea aplikazioan login-a egin daitekeela zerbitzariko DBaren kontra.
- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - [zerbitzaria_komandera_android](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/zerbitzaria_komandera_android) (Android Studio, Kotlin `2.2.10` + Jetpack Compose + Retrofit) errorerik gabe konpilatzen da (`0` errore, `0` warning) eta **Samsung SM-A376B** gailu fisikoan zein emuladorean probatuta dago.
  - 3 bloketako PIN login pantaila (`Jantokia`, `Barra`, `Admin`) REST APIaren (`/api/v1`) bidez zuzenean MySQL datu-basearen kontra autentifikatzen da ([01_CHECKLIST_ETA_ERRUBRIKA.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/zerbitzaria_komandera_android/docs/01_CHECKLIST_ETA_ERRUBRIKA.md)).

---

### 5. Txat Aplikazioa 1.0 (`PZP - Joseba`)
- **Entregatu beharrekoa:** **TPV-ak eta tabletak** txat-a izan dezatela, funtzionatzen duela ziurtatuz.
- **Egoera:** ⚠️ **Partzialki beteta**
- **Eginda dagoena:**
  - Mahaigaineko **TPV C#** aplikazioak (`desktop_tpv_csharp` → `TxataForm.cs`) eta **Gerente JavaFX** aplikazioak (`admin_desktop_java` → `TxataKontrolagailua.java`) txata dute (`TxataController.cs` + `txat_mezuak` taula).
  - Gainera, socket zerbitzari bat dago [TxatZerb](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/TxatZerb/TxatZerb/Taldea1_TxatZerbitzaria.csproj) karpetan (C# .NET 8.0).
- **Falta dena:**
  - **Tableteko / Mugikorreko Android aplikazioak (`zerbitzaria_komandera_android`) EZ dauka txat funtzionalitaterik inplementatuta.** Tabletetik txatean parte hartu ahal izateko, `TxataScreen.kt` pantaila (edo botoia) gehitu behar da Android aplikazioan.

---

### 6. LINUX zerbitzaria muntatua: APACHE, API, PHP Admin // WorkBench (`SI - Estebe`)
- **Entregatu beharrekoa:** MiniPC batean muntatuta (talde lana) eta VirtualBox-en (indibiduala).
- **Egoera:** ✅ **Beteta (2026-12-02an eguneratuta)**
- **Ebidentzia:**
  - **MiniPC fisikoa (`1taldea-dmz`, `192.168.20.10`, VLAN 20 DMZ):** Ubuntu Server 26.04.1 LTS muntatuta; Docker bidez **Apache/PHP (`jatetxea_web_dmz :80`)**, **.NET 10 REST API (`jatetxea_api_dmz :5050/health` → `Healthy`, `192.168.10.5:3306`)**, **phpMyAdmin (`jatetxea_phpmyadmin_dmz :8081` → `HTTP/1.1 200 OK`, `PMA_HOST=192.168.10.5`)** eta **Odoo 17 (`:8070`)** martxan.
  - **VirtualBox VM (`Erronka-Ubuntu`, `192.168.20.10` + `Erronka-OPNsense`):** Apache (`:80`), API (`:5050`), **phpMyAdmin (`:8081`)** eta **Adminer (`:8082`)** edukiontziak `192.168.10.5`-era eguneratuta eta OPNsense `OPT1` arauak `192.168.10.5/32`-ra eguneratuta.

---

### 7. WIN2025 Server: MySQL, DHCP, DNS, Active Directory, Web, DB, Erabiltzaileak/Taldeak/GPOak (`SI - Estebe`)
- **Entregatu beharrekoa:** MiniPC batean muntatuta (talde lana) eta VirtualBox-en (indibiduala).
- **Egoera:** ✅ **Beteta**
- **Ebidentzia (2026-12-02an egiaztatuta):**
  - **MiniPC fisikoa (`WIN-U1CN1H8S33S`, `192.168.10.5/24`):**
    - `MySQL84` (`jatetxea_db`, 18 taula + 3 bista), `DHCPServer` (Scope `192.168.10.10–254` `Active`, AD-n baimenduta `192.168.10.5`-ekin), `DNS` (`jatetxea.local`), `ADWS` (6 OU, 7 talde, 15 langile, 3 GPO pertsonalizatu), SMB ABE (`C:\Jatetxea`) eta IIS (`W3SVC`) guztiak aktibo.
  - **VirtualBox VM (`Erronka-WinServer2025`, `192.168.10.5/24`):**
    - Zerbitzu berberak aktibo (`192.168.10.5/24`, DHCP `192.168.10.10–254` AD-n baimenduta + `192.168.10.10` erreserba `Erronka-Windows11-Pro` VM-arentzat egiaztatuta, AD/DNS/GPO/SMB ABE/IIS/MySQL84).

---

### 8. Ekipo guztietan (zerbitzari eta mahai gainekoetan): Update + Antivirus (`Z - Estebe`)
- **Entregatu beharrekoa:** Aurreko ataleko ekipo guztiak sistema eguneratuta eta antibirusa instalatuta.
- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - **WinServer 2025 (fisikoa eta VM):** Windows Defender aktibo (`AntivirusEnabled=True`, `RealTimeProtectionEnabled=True`) eta sinadurak eguneratuta.
  - **Ubuntu DMZ (fisikoa eta VM):** `apt-get upgrade -y` eginda (`0` pakete zain fisikoan) eta **ClamAV** (`clamav`, `clamav-daemon`, `clamav-freshclam`) instalatuta eta aktibo.
  - **Windows 11 Pro VM (`Erronka-Windows11-Pro`):** Windows Defender aktibo eta sinadurak eguneratuta ([Checklist_zibersegurtasuna_sistema_fisikoa_azterketa.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/sistema_informatikoak_zibersegurtasuna/Checklist_zibersegurtasuna_sistema_fisikoa_azterketa.md), [Checklist_zibersegurtasuna_VM_lokala_azterketa.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/sistema_informatikoak_zibersegurtasuna/Checklist_zibersegurtasuna_VM_lokala_azterketa.md)).

---

## 2. Mugarria %100ean Ixteko Ekintza-Zerrenda

1. **[5. puntua — PZP]** Gehitu txat pantaila/modulu bat Android aplikazioan (`zerbitzaria_komandera_android`) tabletetik ere txata erabili ahal izateko.
2. ~~**[6. puntua — SI]** Gehitu `phpmyadmin` edukiontzia MiniPC fisikoan eta eguneratu VM birtualak `192.168.10.5`-era.~~ ✅ **Eginda (2026-12-02)**
