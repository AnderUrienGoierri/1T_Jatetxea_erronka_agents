# Active Directory (`jatetxea.local`), Erabiltzaile/Taldeak eta Windows 11 Pro Bezeroaren Konfigurazioa

**Data:** 2026-12-01

**Proiektua:** 1T Jatetxea — Goierri Eskola (2. Maila Zibersegurtasuna eta Sare Sistemak)

**Inplikatutako VMak:** `Erronka-WinServer2025` (`ERRONKA-WINSERV`) eta `Erronka-Windows11-Pro` (`WINDOWS11PRO1T`)

---

## 1. Helburua eta Arkitektura

Dokumentu honek `1T Jatetxea` domeinuan (`jatetxea.local`) egindako Active Directory erabiltzaile, segurtasun-talde, sare-karpeta (`SMB + Access-Based Enumeration + NTFS ACL`) eta **Windows 11 Pro** bezero-makinaren integrazio eta egiaztapen osoa jasotzen du.

| Makina Birtuala | Ostalari-izena | Sistema Eragilea | Sare Interfazeak | Funtzioa |
| :--- | :--- | :--- | :--- | :--- |
| **`Erronka-WinServer2025`** | `ERRONKA-WINSERV` | Windows Server 2025 | `Ethernet` (NAT `10.0.2.15`) · `Ethernet 2` (`intlan`, `192.168.10.10/24`) | Active Directory DC (`jatetxea.local`), DNS, DHCP, Fitxategi Zerbitzaria (`\\ERRONKA-WINSERV\Jatetxea`) |
| **`Erronka-Windows11-Pro`** | `WINDOWS11PRO1T` | Windows 11 Pro (64-bit) | `Ethernet` (NAT `10.0.2.15`, SSH `2222→22`) · `Ethernet 2` (`intlan`, `192.168.10.101/24`) | Domeinuko lanpostu bezeroa (`jatetxea.local`) |

---

## 2. SSH Sarbidearen Konponketa eta Konfigurazioa

Hasierako SSH konexioak `WARNING: REMOTE HOST IDENTIFICATION HAS CHANGED` errorea ematen zuen, `127.0.0.1:2222` portuan aurretik beste makina birtual baten (`arch-vm`) ECDSA gakoa zegoelako `known_hosts` fitxategian, eta Windows 11 Pro-ko tokiko administratzaile-kontua `1T-JATETXEA` delako.

Egindako zuzenketak:

1. Host-gako zaharra ezabatu ostalarian:
   ```powershell
   ssh-keygen -R "[127.0.0.1]:2222"
   ```
2. `1T-JATETXEA@127.0.0.1` (portua `2222`) bidez konektatu eta ostalariaren gako publikoa (`~/.ssh/id_ed25519.pub`) Windows 11 Pro-ko `C:\ProgramData\ssh\administrators_authorized_keys` fitxategian instalatu, NTFS baimen zuzenekin (`SYSTEM:F`, `Administradores:F`).
3. `~/.ssh/config` fitxategian `erronka-win11` aliasa gehitu pasahitzik gabeko sarbide zuzenerako:
   ```sshconfig
   Host erronka-win11
       HostName 127.0.0.1
       Port 2222
       User 1T-JATETXEA
       StrictHostKeyChecking no
   ```

---

## 3. Sare eta DNS Konfigurazioa (`WINDOWS11PRO1T`)

Active Directory domeinua (`jatetxea.local`) behar bezala ebazteko, `Ethernet 2` (`intlan`) interfazeak lehentasuna izan behar du NAT interfazearen (`Ethernet`) gainetik:

- **LAN IPa:** `192.168.10.101/24` (`Ethernet 2`, MAC `08-00-27-61-8B-54`)
- **DNS Zerbitzaria:** `192.168.10.10` (`ERRONKA-WINSERV`)
- **Interfaze-metrikak:** `Ethernet 2` = `5` (lehentasuna), `Ethernet` (NAT) = `50`

Egiaztatutako sare-probak Windows 11 Pro-tik:

- `Resolve-DnsName jatetxea.local -Server 192.168.10.10` → **`192.168.10.10`**
- `Test-NetConnection 192.168.10.10 -Port 389` (LDAP) → **`True`**
- `Test-NetConnection 192.168.10.10 -Port 445` (SMB) → **`True`**

---

## 4. Windows 11 Pro Domeinura Batzea eta Tokiko Baimenak

`WINDOWS11PRO1T` makina `jatetxea.local` domeinura batu da `JATETXEA\Administrador` kontuarekin (`Add-Computer -DomainName 'jatetxea.local' -Force`) eta berrabiarazi da.

Berrabiaraztearen ondorengo egiaztapena:

- **Ostalari-izena:** `WINDOWS11PRO1T`
- **Domeinua:** `jatetxea.local` (`PartOfDomain = True`)
- **Kanal segurua (`Test-ComputerSecureChannel`):** `True`

### Tokiko `Administradores` taldea Windows 11 Pro-n

Rol-banaketa Windows 11 Pro-n bertan ere betetzeko, soilik IT administratzaileak eta kudeatzaileak dira makina lokaleko administratzaileak; gainerako langileak erabiltzaile estandarrak dira:

- `JATETXEA\Admins. del dominio`
- `JATETXEA\GRP_AdminIT`
- `JATETXEA\GRP_Kudeatzaileak`
- `Windows11Pro1T\1T-JATETXEA` (tokiko admin kontua)
- `Windows11Pro1T\Administrador`

---

## 5. Active Directory: OU-ak, Segurtasun-Taldeak eta 15 Erabiltzaileak

Active Directory-ko egitura `OU=1T_Jatetxea,DC=jatetxea,DC=local` adarrean dago antolatuta, **6 OU**, **7 segurtasun-talde** eta **15 erabiltzailerekin**. Proba-ingurunean 15 erabiltzaileek pasahitz bera zuten (`PasswordNeverExpires = $true`, `ChangePasswordAtLogon = $false`, `ScriptPath = jatetxea_logon.bat`); pasahitz hori ordezkatu behar da.

Pertsonen izenak eta erabiltzaile-kontuak anonimizatu dira; ondorengo taulak taldeen banaketa bakarrik erakusten du.

| Erabiltzaile kopurua | OU (`OU=1T_Jatetxea`) | Segurtasun-taldea | Rola / Baimen-maila |
| :---: | :--- | :--- | :--- |
| 4 | `Sistemak_IT` | `GRP_AdminIT` | Admin IT (Guztia + Tokiko Admin) |
| 3 | `Zuzendaritza` | `GRP_Kudeatzaileak` | Kudeatzailea (Guztia + Tokiko Admin) |
| 2 | `Sukaldea` | `GRP_Sukaldariak` | Sukaldaria |
| 3 | `Jantokia` | `GRP_Zerbitzariak` | Zerbitzaria (Jangela + Barra) |
| 2 | `Barra` | `GRP_Barrakoak` | Zerbitzaria (Barra + Jangela) |
| 1 | `Biltegia` | `GRP_Biltegikoak` | Biltegikoa |

> *Oharra:* 15 erabiltzaile guztiak `GRP_LangileGuztiak` taldeko kideak dira ere, karpeta nagusira (`\\ERRONKA-WINSERV\Jatetxea`) eta `07_Komuna_Guztiontzat` karpetara irakurketa-baimenarekin sartu ahal izateko.

---

## 6. Sare-Karpetak (`C:\Jatetxea`), NTFS ACL-ak eta Saio-Hasierako Scripta

`ERRONKA-WINSERV` zerbitzarian `C:\Jatetxea` partekatuta dago `\\ERRONKA-WINSERV\Jatetxea` SMB baliabide gisa, **Access-Based Enumeration (`AccessBased`)** aktibatuta. Horri esker, erabiltzaile bakoitzak fitxategi-esploratzailean **bere taldeak baimenduta dituen karpeta eta aplikazioak bakarrik ikusten ditu** (gainerakoak ezkutatuta geratzen dira).

### NTFS Baimenen Matrizea

| Karpeta (`C:\Jatetxea\...`) | `GRP_AdminIT` | `GRP_Kudeatzaileak` | `GRP_Sukaldariak` | `GRP_Zerbitzariak` + `GRP_Barrakoak` | `GRP_Biltegikoak` | `GRP_LangileGuztiak` |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
| `00_Aplikazioak\Admin_IT` | F | F | — | — | — | — |
| `00_Aplikazioak\Kudeatzaileak` | F | F | — | — | — | — |
| `00_Aplikazioak\Sukaldea` | F | F | RX | — | — | — |
| `00_Aplikazioak\Zerbitzariak` | F | F | — | RX | — | — |
| `00_Aplikazioak\Biltegia` | F | F | — | — | RX | — |
| `01_Zuzendaritza_Kudeaketa` | F | F | — | — | — | — |
| `02_Jantokia_Zerbitzariak` | F | F | — | M | — | — |
| `03_Barra` | F | F | — | M | — | — |
| `04_Sukaldea` | F | F | M | — | — | — |
| `05_Biltegia` | F | F | — | — | M | — |
| `06_Sistemak_IT` | F | F | — | — | — | — |
| `07_Komuna_Guztiontzat` | F | F | — | — | — | RX |

*(Laburdurak: `F` = Kontrol osoa / Full Control, `M` = Aldatu / Modify, `RX` = Irakurri eta Exekutatu / Read & Execute, `—` = Sarbiderik ez eta ikusezina ABE bidez).*

### Saio-Hasierako Script Automatikoa (`NETLOGON\jatetxea_logon.bat` + `jatetxea_logon.ps1`)

`C:\WINDOWS\SYSVOL\sysvol\jatetxea.local\SCRIPTS\jatetxea_logon.bat` eta `jatetxea_logon.ps1` fitxategiak sortu eta 15 erabiltzaileei esleitu zaizkie. Windows 11 Pro-n saioa hastean:

1. `Z:` sare-unitatea automatikoki mapatzen du `\\ERRONKA-WINSERV\Jatetxea` helbidera (`/persistent:yes`).
2. Erabiltzailearen AD segurtasun-taldea aztertzen du eta **mahaigainean bere taldeari dagozkion aplikazioen lasterbideak soilik** sortzen ditu (`Z:\00_Aplikazioak\...` bidean hedatutako binarioetara):

| Taldea | Hedatutako Aplikazioak (`\\ERRONKA-WINSERV\Jatetxea\00_Aplikazioak\...`) | Mahaigaineko Lasterbideak |
| :--- | :--- | :--- |
| **Admin IT / Kudeatzaileak** (`GRP_AdminIT`, `GRP_Kudeatzaileak`) | **Guztiak** (`admin_desktop_java`, `Admin_IT_Zentrala.exe`, `desktop_tpv_csharp`, `desktop_barra_bds`, `desktop_sukaldea_kds`, `desktop_biltegia_stock`) | `1T_Jatetxea_SareKarpeta`, `1T_Kudeaketa_Mahaigaina`, `1T_Admin_IT_Zentrala`, `1T_TPV_Zerbitzariak`, `1T_Barra_BDS`, `1T_Sukaldea_KDS`, `1T_Biltegia_Stock` |
| **Sukaldariak** (`GRP_Sukaldariak`) | `Sukaldea\desktop_sukaldea_kds\` (`desktop-sukaldea-kds-1.0.0.jar`) | `1T_Jatetxea_SareKarpeta`, `1T_Sukaldea_KDS` |
| **Zerbitzariak — Jangela + Barra** (`GRP_Zerbitzariak`, `GRP_Barrakoak`) | `Zerbitzariak\desktop_tpv_csharp\` (`Jatetxea.Desktop.exe`) + `Zerbitzariak\desktop_barra_bds\` (`desktop-barra-bds-1.0.0.jar`) | `1T_Jatetxea_SareKarpeta`, `1T_TPV_Zerbitzariak`, `1T_Barra_BDS` |
| **Biltegikoak** (`GRP_Biltegikoak`) | `Biltegia\desktop_biltegia_stock\` (`desktop-biltegia-stock-1.0.0.jar`) | `1T_Jatetxea_SareKarpeta`, `1T_Biltegia_Stock` |

---

## 7. Egiaztapen Probak (`WINDOWS11PRO1T` Bezerotik)

`Erronka-Windows11-Pro` makina berrabiarazi ondoren, rol bakoitzeko erabiltzaile batekin autentifikazioa eta SMB + ABE ikusgarritasuna zuzenean egiaztatu dira. Kontuak anonimizatu dira:

| Rola | Ikusitako Karpetak (`\\ERRONKA-WINSERV\Jatetxea`) | Ikusitako Aplikazioak (`00_Aplikazioak`) | Emaitza |
| :--- | :--- | :--- | :---: |
| Admin IT | Guztiak (`00`..`07`) | `Admin_IT`, `Biltegia`, `Kudeatzaileak`, `Sukaldea`, `Zerbitzariak` | **OK** |
| Kudeatzailea | Guztiak (`00`..`07`) | `Admin_IT`, `Biltegia`, `Kudeatzaileak`, `Sukaldea`, `Zerbitzariak` | **OK** |
| Sukaldaria | `00_Aplikazioak`, `04_Sukaldea`, `07_Komuna_Guztiontzat` | `Sukaldea` | **OK** |
| Zerbitzaria (Jangela) | `00_Aplikazioak`, `02_Jantokia_Zerbitzariak`, `03_Barra`, `07_Komuna_Guztiontzat` | `Zerbitzariak` | **OK** |
| Zerbitzaria (Barra) | `00_Aplikazioak`, `02_Jantokia_Zerbitzariak`, `03_Barra`, `07_Komuna_Guztiontzat` | `Zerbitzariak` | **OK** |
| Biltegikoa | `00_Aplikazioak`, `05_Biltegia`, `07_Komuna_Guztiontzat` | `Biltegia` | **OK** |

### Erabiltzaile-proba egiteko jarraibideak (Windows 11 Pro GUI)

1. Ireki `Erronka-Windows11-Pro` VirtualBox leihoa.
2. Saio-hasierako pantailan klikatu **Otro usuario** (behean ezkerrean).
3. Sartu baimendutako erabiltzailea formatu honetan: `JATETXEA\<erabiltzailea>`.
4. Sartu erabiltzailearen pasahitza; ez gorde dokumentazioan.
5. Saioa irekitzean, ireki Fitxategi Esploratzailea (`Z:\`) edo mahaigaineko lasterbideak eta egiaztatu dagozkion karpeta eta aplikazioak soilik agertzen direla.

---

## 8. Windows 11 Pro Bezeroaren Zibersegurtasun Checklist Betetzea

Bezero-makinaren zibersegurtasun checklist-eko bi blokeak osorik ezarri eta egiaztatu dira `Erronka-Windows11-Pro` (`WINDOWS11PRO1T`) makinan:

### 8.1. Erabiltzailearen PC Birtualizatua (Aplikazioak eta Konprimitzaileak)

| Aplikazioa | Bertsioa / Iturria | Egiaztatutako Bidea | Egoera |
| :--- | :--- | :--- | :---: |
| **Microsoft Office** | Microsoft 365 Apps (`es-es`, ODT ofiziala: Word, Excel, PowerPoint, Access, Outlook) | `C:\Program Files\Microsoft Office\root\Office16\WINWORD.EXE` | **Instalatuta** |
| **LibreOffice** | `26.8.3` (x64 MSI, `ALLUSERS=1`) | `C:\Program Files\LibreOffice\program\soffice.exe` | **Instalatuta** |
| **7-Zip** | `24.09` (x64) | `C:\Program Files\7-Zip\7z.exe` | **Instalatuta** |
| **WinRAR** | `7.23` (`es`, x64) | `C:\Program Files\WinRAR\WinRAR.exe` | **Instalatuta** |

### 8.2. Autentifikazio-Faktore Bikoitza (2FA — `multiOTP Credential Provider`)

Windows 11 Pro-ko saio-hasieran 2FA (TOTP, RFC 6238 — Google Authenticator / Microsoft Authenticator-ekin bateragarria) ezarri da **multiOTP Credential Provider (`v5.10.4.1`)** erabiliz:

- **Credential Provider CLSID:** `{FCEFDFAB-B0A1-4C4D-8B2B-4FF4E0A3D978}` (`multiOTPCredentialProvider`)
- **Domeinua:** `multiOTPFlatDomain = JATETXEA`
- **Larrialdi-kontu salbuetsia:** `excluded_account = 1T-JATETXEA` (tokiko admin sarbidea blokeatzea saihesteko)
- **Politika:** `multiOTPWithout2FA = 1` (TOTP tokena aktibatuta duten erabiltzaileei 6 digituko kodea eskatzen zaie; gainerakoek pasahitzarekin sartu ahal izango dute tokena esleitu arte).

#### Konfiguratutako TOTP Tokenak (6 digitu · 30 segundo · SHA1)

TOTP aktibatuta zegoen Admin IT eta sukaldari kontu banatan. Kontuak anonimizatu dira, eta TOTP gakoak ez dira dokumentazioan gordetzen. Aurretik jasotako gakoak ordezkatu behar dira.

### 8.3. Berreskuratze-Puntuak (Windows System Restore)

- **Windows System Protection:** aktibatuta `C:\` unitatean (`Enable-ComputerRestore -Drive "C:\"`).
- **Windows Berreskuratze-puntua:** `#1 — 1T_Jatetxea_AD_Apps_2FA` (`Get-ComputerRestorePoint` bidez egiaztatua, `2026-12-01`).
- **VirtualBox Snapshot oharra:** makina itzalita zegoela **`Virtual_intlan_AD_2FA_Apps`** snapshot-a atera da (`UUID: 827dfe5a-e9a0-45e5-b6b8-dac17d4f2173`), ingurune birtualeko egoera edozein unetan leheneratu ahal izateko.

---

## 9. Eskolako Sare Fisikoarekin Integrazioa (`Bridged` → `WIN-U1CN1H8S33S`, `192.168.10.19`)

2026-12-01ean `Erronka-Windows11-Pro` makina birtuala zuzenean **2104 gelako LAN sare fisikora** lotu da erabiltzaile bakoitzak bere kontu eta pasahitzarekin saioa has dezan:

1. **Zerbitzari fisikoa (`WIN-U1CN1H8S33S`, `192.168.10.19`):** `jatetxea.local` domeinu-kontrolatzaile (AD DS + DNS, `192.168.10.1` forwarder-arekin) gisa sustatu da; 6 OU, 7 talde, 15 langile, 3 GPO pertsonalizatu, `C:\Jatetxea` + SMB `AccessBased` partekatzeak eta `NETLOGON\jatetxea_logon.bat/.ps1` sortu dira, eta DHCP `006 Servidores DNS` → `192.168.10.19` + `015` → `jatetxea.local` ezarri dira.
2. **VirtualBox sare eta CPU ezarpenak:** `cpus=4` ezarri da (UEFI `DXE_AP` trabatzea saihesteko) eta `NIC 2` `Bridged` modura aldatu da `Realtek USB GbE Family Controller #4` (`Ethernet 6`, LAN fisikoa) txartelean (`192.168.10.33/24` DHCP bidez). `OpenSSH-Server-In-TCP` suebaki-araua `Domain,Private` profiletara zabaldu da.
3. **Domeinu-lotura eta proba egiaztatuak:** `WINDOWS11PRO1T` domeinu fisikora batu da (`Test-ComputerSecureChannel = True`, `gpupdate /force` ondo). `anderu`, `ainhoa_chef`, `mikel_zerb` eta `kepa_biltegi` kontuekin autentifikazioa eta `\\WIN-U1CN1H8S33S\Jatetxea`-ko SMB ABE iragazketa zuzenean egiaztatu dira, baita DMZ (`192.168.20.10:80/5050`) eta Interneterako irteera (`8.8.8.8:53`) ere.
4. **Saio-hasiera oharra (`multiOTP`):** `ainhoa_chef` eta `anderu` kontuek TOTP tokena aktibatuta dute (`multiOTP`); gainerako 13 langileek (`julen`, `iker`, `aratz`, `eneko_suk`, `mikel_zerb`, `maite_zerb`, `unai_zerb`, `gorka_barra`, `uxue_barra`, `kepa_biltegi`, `ander_m_zuz`, `joseba_r_zuz`, `estebe_o_zuz`) `JATETXEA\<erabiltzailea>` + pasahitzarekin bakarrik has dezakete saioa (`multiOTPWithout2FA = 1`), eta `1T-JATETXEA` salbuetsita dago.
