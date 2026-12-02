# Laborategi Fisikoa: DHCP Konfigurazioa eta Konexio Egiaztapena (2026-12-01)

Dokumentu honek 2026-12-01ean egindako sare-diagnostikoa, aplikatutako konponketak (OPNsense interfaze-esleipena eta Windows Server 2025 DHCP aukerak) eta **LAN** zein **DMZ** sareetatik egiaztatutako sarbideak jasotzen ditu.

---

## 1. Aurkitutako Arazoak eta Konponketak

### 1.1. OPNsense Interfazeen Esleipena (`re0` ↔ `re1`)
- **Arazoa:** Mahai gaineko switch-eko `LAN` atakan konektatzean, ordenagailuak (`ANDER-SGB5PRO`, `Ethernet 5`) `192.168.20.27` IPa jasotzen zuen (`internal` DNS atzizkiarekin, `192.168.20.1` DHCP zerbitzaritik). OPNsense-en `re0` eta `re1` txartel fisikoak alderantziz esleituta zeuden.
- **Konponketa (`Interfaces → Assignments` + Berrabiaraztea):**
  - **`LAN (lan)`** → `re0` (`00:e0:ff:68:0f:ff`) — `192.168.10.1/24` *(gatewayrik gabe / Auto-detect)*
  - **`OPT1 (opt1)`** → `re1` (`bc:ee:7b:77:22:ec`) — `192.168.20.1/24`
  - **`WAN (wan)`** → `re2` (`00:18:e7:16:65:0c`) — `192.168.115.159/24` *(Gateway: `192.168.115.254`)*
  - Ondoren OPNsense berrabiarazi da interfazeak eta zerbitzuak behar bezala kargatzeko.

### 1.2. Windows Server 2025 DHCP, Active Directory eta GPOak (`192.168.10.19`)
- **DHCP:** `Ámbito [192.168.10.0] Lan → Opciones de ámbito` atalean `003 Enrutador` (`192.168.10.1`), `006 Servidores DNS` (`192.168.10.19`) eta `015 Nombre de dominio DNS` (`jatetxea.local`) konfiguratu eta AD-n baimendu dira (`Add-DhcpServerInDC`).
- **Active Directory (`jatetxea.local`):** `WIN-U1CN1H8S33S` (`192.168.10.19`) domeinu-kontrolatzaile (DC + DNS, forwarder `192.168.10.1`) bihurtu da: **6 OU** (`OU=1T_Jatetxea`), **7 segurtasun-talde**, **15 langile**, **3 GPO pertsonalizatu** (`GPO_1T_Jatetxea_Oinarrizkoa`, `GPO_1T_Langile_Murrizketak`, `GPO_1T_Admin_IT_Kudeaketa`), `C:\Jatetxea` + SMB **Access-Based Enumeration (`AccessBased`)** eta `NETLOGON\jatetxea_logon.bat/.ps1`.
- **Segurtasuna / Eguneraketak:** Windows Defender aktibo (`AntivirusEnabled=True`, `RealTimeProtectionEnabled=True`, sinadurak `01/12/2026 8:18:00` eguneratuta).

### 1.3. Ubuntu DMZ Zerbitzaria (`1taldea-dmz`, `192.168.20.10`)
- **Eguneraketak eta Antibirusa:** Pending zeuden **63 paketeak** eguneratu dira (`apt-get upgrade -y`, `0` eguneraketa geratzen dira) eta **ClamAV** (`clamav`, `clamav-daemon`, `clamav-freshclam`) instalatu eta aktibatu da.
- **Zerbitzuak:** `jatetxea_web_dmz (:80)` HTTP `200`, `jatetxea_api_dmz (:5050/health)` **`Healthy`** (`192.168.10.19:3306` MySQLra konektatuta), eta `odoo-school-odoo-1` + `odoo-school-db-1` martxan.

### 1.4. `Erronka-Windows11-Pro` VM Eskolako Sare Fisikora Lotzea (`Bridged`)
- **VirtualBox Snapshot:** aldaketen aurretik `Virtual_intlan_AD_2FA_Apps` snapshot-a atera da ingurune birtuala gordetzeko.
- **Sare eta CPU konfigurazioa:** `cpus=4` ezarri da (UEFI `DXE_AP` trabatzea saihesteko), `NIC 2` `Bridged` moduan jarri da `Realtek USB GbE Family Controller #4` (`Ethernet 6`, LAN fisikoa) txartelean (`192.168.10.33/24` DHCP bidez, DNS `192.168.10.19`), eta `OpenSSH-Server-In-TCP` suebaki-araua `Domain,Private` profiletara zabaldu da.
- **Domeinu fisikora batzea:** `WINDOWS11PRO1T` domeinu fisikoan (`jatetxea.local` / `WIN-U1CN1H8S33S.jatetxea.local`) sartu da (`Test-ComputerSecureChannel = True`, `gpupdate /force` ondo).
- **Erabiltzaile eta ABE probak (`Windows11Pro1T`-tik `\\WIN-U1CN1H8S33S\Jatetxea`-ra):** `anderu` (guztiak), `ainhoa_chef` (`Sukaldea` + `04_Sukaldea`), `mikel_zerb` (`Zerbitzariak` + `02_Jantokia_Zerbitzariak`) eta `kepa_biltegi` (`Biltegia` + `05_Biltegia`) zuzen autentifikatu eta baimendutako karpetak bakarrik ikusi dituzte. (`multiOTP`: `ainhoa_chef` eta `anderu`-k TOTP kodea dute aktibatuta; gainerako 13 langileak pasahitzarekin sartzen dira `multiOTPWithout2FA=1` politikari esker).

---

## 2. Egiaztatutako Egoera eta Sarbide Probak

### 2.1. Mahai Gaineko Switch-eko `LAN` Atakatik (`192.168.10.0/24`)
- **DHCP bidez jasotako IPa (`Ethernet 5`):** `192.168.10.30` / `255.255.255.0` (`Servidor DHCP: 192.168.10.19`)
- **Gateway-a:** `192.168.10.1`
- **Egiaztatutako konexioak:**
  - **OPNsense (`192.168.10.1`):** Ping `<1ms` (`0%` galera) eta WebGUI `443` portua irekita (`True`).
  - **Windows Server 2025 (`192.168.10.19`):** Ping `2ms` (`0%` galera) eta **RDP (`3389`)** irekita (`True`); Escritorio Remoto (`mstsc`) bidezko konexioa egiaztatuta.
  - **Interneta eta DNSa (`192.168.10.30`-tik):** `ping -S 192.168.10.30 8.8.8.8` (`15ms`, `0%` galera) eta `Resolve-DnsName google.com -Server 192.168.10.1` ondo.

### 2.2. Mahai Gaineko Switch-eko `DMZ` Atakatik (`192.168.20.0/24`)
- **DHCP bidez jasotako IPa (`Ethernet 5`):** `192.168.20.27` / `255.255.255.0` (`Servidor DHCP: 192.168.20.1`, `Sufijo DNS: internal`)
- **Gateway-a:** `192.168.20.1`
- **Egiaztatutako konexioak:**
  - **OPNsense (`192.168.20.1`):** Ping `1ms` (`0%` galera) eta WebGUI `443` portua irekita (`True`).
  - **Ubuntu Server DMZ (`1taldea-dmz`, `192.168.20.10`, `enp1s0`):** **SSH (`22`)** irekita (`True`, RDP `3389` itxita); `ssh taldea1@192.168.20.10` bidez saioa hasita eta egiaztatuta (`Ubuntu 26.04.1 LTS`, `192.168.20.27`-tik konektatuta).
  - **Interneta:** `ping -S 192.168.20.27 8.8.8.8` (`15ms`, `0%` galera).
  - **Zero-Trust Isolamendua (`DMZ → LAN`):** `192.168.20.27`-tik `192.168.10.1` eta `192.168.10.19` blokeatuta daude (ez dute erantzuten).

---

## 3. Erabiltzaileentzako Sarbide Azkarra

| Helburua | Nondik | Komandoa / Helbidea | Kredentzialak |
| :--- | :--- | :--- | :--- |
| **OPNsense WebGUI** | LAN edo DMZ | `https://192.168.10.1` (LAN) / `https://192.168.20.1` (DMZ) | `root` / `opnsense` |
| **Windows Server 2025 (RDP)** | LAN (`192.168.10.x`) | `mstsc` → `192.168.10.19` | `WIN-U1CN1H8S33S\Administrador` / `2MG31taldea` |
| **Ubuntu DMZ (`1taldea-dmz`)** | DMZ (`192.168.20.x`) | `ssh taldea1@192.168.20.10` | `taldea1` / `1Taldea1` |
