# Erronka 1 — sistema fisikoaren zibersegurtasun-checklista

## Azterketa-esparrua

- **Data:** 2026-12-01 *(eguneratua 2026-11-30eko hasierako azterketaren ondoren)*.
- **Helburua:** `CheckList_zibersegurtasuna_Erronka1.pdf` dokumentuko **1. SARE-AZPIEGITURA ETA HEDAPENA 2104 GELAN** mugarria egiaztatzea.
- **Ingurunea:** 2104 gela; `ANDER-SGB5PRO` eramangarria mahai gaineko Cisco SG200-50 switch-eko **LAN** eta **DMZ** ataketara Ethernet (`Ethernet 5`) bidez konektatuta probatu da.
- **Aztertutako frogak:**
  - OPNsense WebGUI (`Interfaces: Assignments`, `Interfaces: [LAN]`) eta kontsola fisikoaren pantaila-argazkiak.
  - Windows Server 2025 DHCP (`dhcpmgmt.msc`, `Opciones de ámbito`) pantaila-argazkiak.
  - Ubuntu Server (`ifconfig enp1s0` eta `ssh` saioa) pantaila-argazkiak.
  - Eramangarriaren `Ethernet 5` interfazetik exekutatutako `ipconfig /all`, `ping`, `Test-NetConnection` eta `Resolve-DnsName` probak (bai LAN `192.168.10.30`etik, bai DMZ `192.168.20.27`tik).

## Egiaztatutako topologia

| Sarea | VLANa | Azpisarea | Atebidea | DHCP Zerbitzaria |
|---|---:|---|---|---|
| LAN | 10 | `192.168.10.0/24` | `192.168.10.1` (`OPNsense re0`) | Windows Server 2025 (`192.168.10.19`) |
| DMZ (`OPT1`) | 20 | `192.168.20.0/24` | `192.168.20.1` (`OPNsense re1`) | OPNsense (`192.168.20.1`) |
| WAN / eskolako sarea | 30 | `192.168.115.0/24` | `192.168.115.254` | Eskolako Fortinet (`WAN_DHCP` → `192.168.115.159`) |

## Egoera-irizpidea

- **Egiaztatua (`☑`):** checklistaren baldintza osoa konfigurazioan eta funtzionamendu-proban baieztatuta.
- **Partzialki egiaztatua (`☐`):** baldintzaren zati baterako froga badago, baina xehetasun bat falta da.
- **Egiaztatu gabe (`☐`):** emandako frogak ez du baldintza baieztatzen.

## 1. Sare-azpiegitura eta hedapena — 2104 gela

| Egiaztatu beharreko puntua | Egoera | Egiaztatutako frogak (2026-12-01) |
|---|---|---|
| ☑ **VLAN bidezko segmentazioa:** langile mota bakoitzak VLAN propioa du. | **Egiaztatua (LAN / DMZ / WAN)** | OPNsense-en 3 sare bereizi daude (`re0` LAN `192.168.10.0/24`, `re1` OPT1/DMZ `192.168.20.0/24`, `re2` WAN `192.168.115.0/24`). Mahai gaineko switch-eko `LAN` atakan `192.168.10.30/24` jasotzen da eta `DMZ` atakan `192.168.20.27/24`. Gainera, DMZ (`192.168.20.27`) sareatik LAN (`192.168.10.1`, `192.168.10.19`) blokeatuta dagoela egiaztatu da. |
| ☑ **Mahai gaineko switchetatik konektibitatea:** switch bakoitzetik zerbitzarietara eta Internetera sarbidea dago. | **Egiaztatua** | • **LAN (`192.168.10.30`):** `192.168.10.1` (`<1 ms`, `443/TCP` `True`), `192.168.10.19` (`2 ms`, `3389/TCP` `True`), `8.8.8.8` (`15 ms`, `0%` galera) eta `google.com` DNS ebazpena.<br>• **DMZ (`192.168.20.27`):** `192.168.20.1` (`1 ms`, `443/TCP` `True`), `192.168.20.10` (`22/TCP` `True`) eta `8.8.8.8` (`15 ms`, `0%` galera). |
| ☑ **Hasierako suebakia (OPNsense PC-zerbitzarian):** armairuan muntatuta, LAN eta WAN sareak elkar ikusteko oinarrizko konfigurazioarekin. | **Egiaztatua** | `OPNsense 25.7 (amd64)` (`OPNsense.internal`) kontsolan eta WebGUIn egiaztatuta: `LAN (re0)` `192.168.10.1/24`, `OPT1 (re1)` `192.168.20.1/24` eta `WAN (re2)` `192.168.115.159/24` (`WAN_DHCP` aktibo, `192.168.115.254` atebidearekin). LAN → Internet bideratzea probatuta eta funtzionatzen. |
| ☑ **Windows 2025 zerbitzaria (2104 gela):** suebakiaren bidez Internet eta mahaiko ekipoetatik Escritorio virtual sarbidea. | **Egiaztatua** | `WIN-U1CN1H8S33S` (`192.168.10.19/24`) aktibo dago, LANeko DHCP zerbitzaria ematen du (`003 Enrutador: 192.168.10.1`, `006 DNS: 192.168.10.1`), `3389/TCP` (RDP) `True` da eta `mstsc` bidezko Escritorio remoto saioa mahai gaineko ekipotik egiaztatu da. |
| ☑ **Ubuntu zerbitzaria (2104 gela):** suebakiaren bidez Internet eta mahaiko ekipoetatik SSH sarbidea. | **Egiaztatua** | `1taldea-dmz` (`Ubuntu 26.04.1 LTS`, `enp1s0: 192.168.20.10/24`) aktibo dago. `22/TCP` (SSH) `True` da eta mahai gaineko ekipotik (`192.168.20.27`) `ssh` bidezko saio-hasiera egiaztatu da. DMZ sareak `192.168.20.1` suebakiaren bidez Interneterako irteera baduela egiaztatu da (`8.8.8.8`, `15 ms`). |

## Ezarritako konponketak eta konfigurazioa (2026-12-01)

1. **OPNsense interfaze-trukea:** `Interfaces → Assignments` atalean `LAN` (`re0`, `00:e0:ff:68:0f:ff`) eta `OPT1` (`re1`, `bc:ee:7b:77:22:ec`) behar bezala esleitu eta OPNsense berrabiarazi da.
2. **Windows Server 2025 (`WIN-U1CN1H8S33S`, `192.168.10.19`) AD + DNS + DHCP + GPO + ABE:**
   - Active Directory (`jatetxea.local`, `JATETXEA`) sustatua (`ADWS`, `DNS`, `DHCPServer`, `MySQL84`, `W3SVC`, `sshd`, `WinDefend` aktibo).
   - DNS forwarder `192.168.10.1` konfiguratuta eta DHCP `Ámbito [192.168.10.0] Lan` eguneratuta (`003 Enrutador: 192.168.10.1`, `006 Servidores DNS: 192.168.10.19`, `015 Nombre de dominio DNS: jatetxea.local`).
   - 6 OU (`OU=1T_Jatetxea`), 7 segurtasun-talde, 15 erabiltzaile, 3 GPO pertsonalizatu (`GPO_1T_Jatetxea_Oinarrizkoa`, `GPO_1T_Langile_Murrizketak`, `GPO_1T_Admin_IT_Kudeaketa`), `C:\Jatetxea` + SMB `AccessBased` (`Jatetxea`, `Aplikazioak`) + `NETLOGON\jatetxea_logon.bat/.ps1` eta Defender sinadurak (`2026-12-01`) ezarrita.
3. **Ubuntu DMZ (`1taldea-dmz`, `192.168.20.10`):** 63 pakete eguneratuta (`0` geratzen dira), `clamav` / `clamav-daemon` / `clamav-freshclam` aktibo, eta Docker `jatetxea_web_dmz (:80 -> 200)` + `jatetxea_api_dmz (:5050/health -> Healthy, 192.168.10.19:3306)` egiaztatuta.
4. **Windows 11 Pro VM (`Erronka-Windows11-Pro` / `WINDOWS11PRO1T`) Sare Fisikoan:**
   - VirtualBox snapshot-a (`Virtual_intlan_AD_2FA_Apps`) aterata aurretik; ondoren `NIC 2` `Bridged` moduan jarrita (`Realtek USB GbE Family Controller #4`, DHCP `192.168.10.33/24`, `--cpus 4`) eta `WIN-U1CN1H8S33S.jatetxea.local` domeinu fisikora batuta.
   - `Test-ComputerSecureChannel = True`, `gpupdate /force` + `gpresult /r` (`WIN-U1CN1H8S33S.jatetxea.local`), eta 4 rol ezberdineko AD erabiltzaileekin saio-hasiera eta SMB ABE ikusgarritasuna egiaztatuta (`anderu`, `ainhoa_chef`, `mikel_zerb`, `kepa_biltegi`).

## Egiaztatutako proben laburpena

| Ingurunea / Iturburua | Proba | Emaitza |
|---|---|---|
| LAN (`192.168.10.32`) | `ipconfig` + `WIN-U1CN1H8S33S` (`192.168.10.19`) | `192.168.10.32/24`, GW `192.168.10.1`, RDP `3389`, SSH `22`, AD `88/389`, SMB `445`, MySQL `3306` |
| LAN (`192.168.10.19`) → DMZ (`192.168.20.10`) | `Test-NetConnection` (`22`, `80`, `5050`) | Hirurak `True` (LAN → DMZ sarbidea egiaztatuta) |
| DMZ (`192.168.20.10`) → LAN (`192.168.10.19`) | `curl http://127.0.0.1:5050/health` + `:80` | API `200 Healthy` (`MySQL 192.168.10.19:3306`), Web `200 OK` |
| DMZ (`192.168.20.27`) → LAN (`192.168.10.1`, `.19`) | Ping + `443` | Blokeatuta (Zero-Trust isolamendua) |
| Ubuntu DMZ (`192.168.20.10`) | `apt` + `clamav-daemon` + `clamav-freshclam` | `0` eguneraketa zain, `clamav-daemon` & `freshclam` `active` |
| WinServer 2025 (`192.168.10.19`) | Defender + AD + GPO + ABE | Defender `True` (`2026-12-01 08:18`), 15 AD erabiltzaile, 3 GPO, `AccessBased` |
| Win11 VM (`192.168.10.33`, `Bridged`) | AD + `gpresult` + ABE (`anderu`, `ainhoa_chef`, `mikel_zerb`, `kepa_biltegi`) + Internet/DMZ | `Test-ComputerSecureChannel = True`, ABE rol bakoitzari egokituta, DMZ `:80/:5050` & `8.8.8.8:53` `True` |
