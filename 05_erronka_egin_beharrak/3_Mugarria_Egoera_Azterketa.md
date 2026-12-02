# 3. Mugarria: Erronkaren Entrega — Egoeraren eta Dokumentazioaren Azterketa

> **Azterketa-data:** 2026-12-02  
> **Oinarrizko dokumentuak:** [3_1_mugarria.png](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/3_1_mugarria.png) eta [3_2_mugarria.png](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/3_2_mugarria.png)  
> **Helburua:** 3. Mugarriko (Erronkaren azken entrega) 17 puntuak sistema osoan betetzen diren egiaztatzea, eta falta diren entregagarriak zehatz deskribatzea.

---

## Laburpen Exekutiboa

**3. Mugarriko 17 puntuetatik:**

- ✅ **14 puntu guztiz beteta daude (`14/17`)**
- ⚠️ **1 puntu partzialki beteta (`1/17`):** Git-en parte-hartzaile guztien commit-ak.
- ❌ **2 puntu falta dira (`2/17`):** Mugikorretarako garapen-teknologien dokumentua (`IE1`) eta Java hari eta socket bidezko txat aplikazioa + dokumentazioa (`PZP`).

|   #    | Egin beharreko lana                                                                                                               | Modulua - Irakaslea |      Egoera      | Laburpena / Falta dena                                                                                                                                                                  |
| :----: | :-------------------------------------------------------------------------------------------------------------------------------- | :------------------ | :--------------: | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **1**  | Aplikazioa Android Studion, DB sarbidearekin (`IE2`)                                                                              | MP - Joseba         |  ✅ **Beteta**   | `zerbitzaria_komandera_android` (Kotlin + Compose + Retrofit → MySQL), kodea, dokumentazioa eta kapturak prest. _(Xehetasuna: `README.md` 3. lerroan izena jarri)._                     |
| **2**  | Gailu mugikorretarako garapen-teknologien azterketa (`IE1`)                                                                       | MP - Joseba         | ❌ **Falta da**  | Ez dago mugikorretarako garapen-teknologiak (Kotlin/Compose, Swift, Flutter, React Native, MAUI, PWA) aztertzen eta ebaluatzen dituen dokumentu digitalik.                              |
| **3**  | Aplikazio bat sortzea **Javan**, hariak eta socket-ak erabiliz txata sortzeko                                                     | PZP - Joseba        | ❌ **Falta da**  | `TxatZerb` socket zerbitzaria **C#**-n dago (ez Javan), eta app-etako txata HTTP REST API bidezkoa da. Java `ServerSocket`/`Socket` + `Thread` txata eta bere dokumentazioa falta dira. |
| **4**  | ODOO ERP instalazioa Windows/Linux zerbitzarian (argazkiak, instalazio/lizentzia mota)                                            | EKS - Ander         |  ✅ **Beteta**   | `ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.pdf` (+ `.md`) argazkiekin (`img/00..14.png`), Docker Compose _On-Premise_ eta `LGPL-3` lizentzia azalduta.                                |
| **5**  | Enpresan erabiliko den Moduluaren azalpena eta datu "errealak"                                                                    | EKS - Ander         |  ✅ **Beteta**   | Txosten berean `Employees / HR` + `jatetxea_hr` modulua, justifikazioa eta datu errealak (15 langile, 6 sail, 15 kontratu, 53 fitxaketa, oporrak) jasota.                               |
| **6**  | Dokumentazioa ongi osatuta entregatu (Klase diagrama)                                                                             | IG - Ander          |  ✅ **Beteta**   | `klase_diagrama.drawio.pdf` (3 orri bektorial: Sistema Osoa, Gerente JavaFX, TPV C#) eta `interfaze_garapena_txostena.md` osatuta.                                                      |
| **7**  | C# eta Javako aplikazioak OOP + Git-en **parte-hartzaile guztien commit-ak**                                                      | IG - Ander          | ⚠️ **Partziala** | C# eta Java aplikazioak OOP osoarekin GitHub-en igota daude, **baina `git shortlog -sn --all`-en egile bakar baten commit-ak agertzen dira (`Ander Urien Goierri`)**.                   |
| **8**  | Aplikazio guztietako diseinu sistema + **Nielsen eta Gestalt**                                                                    | IG - Ander          |  ✅ **Beteta**   | `T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf` + `interfaze_garapena_txostena.md` (10. atala: Nielsen 5 heuristiko; 11. atala: Gestalt 4 lege justifikatuta).                           |
| **9**  | TPV aplikazioa garatzea (Visual .Net, GitHub-en igota)                                                                            | DA - Ander          |  ✅ **Beteta**   | `desktop_tpv_csharp` (`.NET 10.0-windows` WinForms) osorik garatuta eta GitHub-en igota.                                                                                                |
| **10** | MYSQL Server (instalatuta + Hibernate-ekin bat etortzea)                                                                          | DA - Ander          |  ✅ **Beteta**   | MySQL 8.4 (`192.168.10.5:3306`, `jatetxea_db`, 18 taula + 3 bista) eta FluentNHibernate mapeoak (`17` mapeo) guztiz bat datoz (`Healthy`).                                              |
| **11** | APIa garatu (NHibernate erabilita)                                                                                                | DA - Ander          |  ✅ **Beteta**   | `backend_rest_api_csharp` (.NET 10 + FluentNHibernate, `NHibernateHelper.cs`, `OinarrizkoRepository.cs`, 15 kontroladore).                                                              |
| **12** | Transakzioen zerrenda (dokumentuan kodeari erreferentzia eginez)                                                                  | DA - Ander          |  ✅ **Beteta**   | `nhibernate_migrazioa_eta_transakzioak.md` (5. atala) eta `T1_jatetxea_erronka_balidazioak_transakzioak.pdf` dokumentuetan kontroladorez kontroladore azalduta.                         |
| **13** | Konkurrentzi kontrola (dokumentuan kodeari erreferentzia eginez)                                                                  | DA - Ander          |  ✅ **Beteta**   | `nhibernate_migrazioa_eta_transakzioak.md` (6. eta 7. atalak): `ReadCommitted` + `LockMode.Upgrade` eta 9 konkurrentzia-egoera kode-erreferentziekin.                                   |
| **14** | OPNsense segurtasun aurreratua (`LAN→Inet`, `DMZ→Inet`, `LAN→DMZ`, `DMZ→LAN`) + justifikazioa                                     | Z - Estebe          |  ✅ **Beteta**   | Zero-Trust arauak fisikoan zein birtualean aplikatuta (`192.168.10.5:3306` eta `:53` salbuespenekin) eta justifikatuta.                                                                 |
| **15** | Wi-Fi instalatu (**Word dokumentua** konfigurazioa azalduz)                                                                       | IS - Estebe         |  ✅ **Beteta**   | Wi-Fi APa (`Cisco Linksys WRT160N V2`, DMZ VLAN 20) instalatuta eta Word dokumentua (`wifi_ap_dmz_dokumentazioa.docx`) sortuta.                                                         |
| **16** | Erabiltzailearen PCa (Win 11 birtualizatua): MS Office, LibreOffice, Konprimitzaileak, Berreskuratze puntuak, Antivirusa, **2FA** | SI - Estebe         |  ✅ **Beteta**   | `Erronka-Windows11-Pro` VM-an denak instalatuta eta egiaztatuta: Office 365, LibreOffice 26.8.3, 7-Zip + WinRAR, System Restore `#1` + VBox snapshot, Defender, **multiOTP 2FA**.       |
| **17** | Segurtasun politika (**Word-en entregatuta**)                                                                                     | Z - Estebe          |  ✅ **Beteta**   | `1T_Jatetxea_Segurtasun_Politika.docx` Word dokumentua sortuta (CIA, rolak, 2FA, Zero-Trust, antibirusa, backupak, DBEO/RGPD).                                                          |

---

## Puntu Bakoitzaren Azterketa Xehatua

### 1. Aplikazioa Android Studion, datu-baseetarako sarbidearekin (`MP - Joseba` · `IE2`)

- **Egoera:** ✅ **Beteta**
- **Azalpena:** [zerbitzaria_komandera_android](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/zerbitzaria_komandera_android) Kotlin + Jetpack Compose + Retrofit aplikazio osoa da (`19` REST endpoint → MySQL DB), `img/` karpetako pantaila-argazkiekin, Figma v2.0 diseinuekin eta [01_CHECKLIST_ETA_ERRUBRIKA.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/zerbitzaria_komandera_android/docs/01_CHECKLIST_ETA_ERRUBRIKA.md) egiaztapenarekin.
- **Xehetasun txikia:** [README.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/zerbitzaria_komandera_android/README.md) fitxategiaren 3. lerroan `[Zure Izena / Bikotearen Izenak]` ordezkatzea.

---

### 2. Gailu mugikorretarako garapen-teknologien azterketa (`MP - Joseba` · `IE1`)

- **Egoera:** ❌ **Falta da**
- **Zer falta den:** Dokumentu digital bat (`.md`/`.pdf`/`.docx`) gailu mugikorretarako egungo garapen-teknologiak deskribatu, konparatu eta ebaluatzen dituena:
  - **Natiboak:** Android (Kotlin + Jetpack Compose / Java + XML) eta iOS (Swift + SwiftUI).
  - **Multiplataforma konpilatuak / natiboak:** Flutter (Dart), React Native (JS/TS), Kotlin Multiplatform (KMP), .NET MAUI.
  - **Hibridoak / Web:** Ionic / Capacitor, Progressive Web Apps (PWA).
  - **Ebaluazioa eta justifikazioa:** Errendimendua, UI/UX, mantentzea, hardware-sarbidea eta zergatik aukeratu den **Kotlin + Jetpack Compose** zerbitzarien komanderarako (eta Flutter bezeroentzat).

---

### 3. Aplikazio bat sortzea Javan, hariak eta socket-ak erabiliz txata sortzeko (`PZP - Joseba`)

- **Egoera:** ❌ **Falta da (hizkuntza eta teknologia ez datoz bat)**
- **Egungo egoera:**
  - [TxatZerb](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/TxatZerb/TxatZerb/Taldea1_TxatZerbitzaria.csproj) socket zerbitzaria **C# (.NET 8.0)**-n dago idatzita, ez Javan.
  - Gerente JavaFX (`TxataKontrolagailua.java`) eta TPV C# (`TxataForm.cs`) aplikazioek **HTTP REST API** (`TxataController.cs`) erabiltzen dute txaterako, ez Java Socket-ak.
- **Zer falta den:**
  1. **Java zerbitzari bat** `java.net.ServerSocket` + `Socket` + `Thread` / `ExecutorService` erabiliz bezero anitz aldi berean kudeatzeko (broadcast / gelak).
  2. **Java bezero bat** (kontsola edo JavaFX/Swing UI) `Socket` + irakurketa-hariarekin.
  3. **Dokumentazioa:** azalpena, kodea eta funtzionamenduaren pantaila-kapturak (+ zuzeneko demoa).

---

### 4 & 5. ODOO ERP instalazioa eta Moduluaren azalpena (`EKS - Ander`)

- **Egoera:** ✅ **Beteta (bi puntuak)**
- **Ebidentzia:** [ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/enpresa_kudeaketa_sistemak/ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.pdf) eta [ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/enpresa_kudeaketa_sistemak/ENPRESA_KUDEAKETA_SISTEMAK_ODOO_17_TXOSTENA.md) dokumentuetan:
  - Instalazio bitarteko **15 argazki** azalpenekin (`img/00..14.png`).
  - Instalazio mota (**On-Premise Docker Compose**, Ubuntu Linux zerbitzarian) eta lizentzia mota (**LGPL-3**, Odoo 17 Community).
  - Moduluaren aukeraketa eta justifikazioa (`Employees / HR` + `jatetxea_hr`), eta **datu errealak** (15 langile, 6 sail, organigrama, 15 lan-kontratu, 53 fitxaketa, 2026ko oporrak/bajak).

---

### 6, 7 & 8. Interfazeen Garapena: Klase Diagrama, OOP + Git Commit-ak, Diseinu Sistema + Nielsen & Gestalt (`IG - Ander`)

- **6. Klase diagrama:** ✅ **Beteta** — [klase_diagrama.drawio.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/04_dokumentazioa/garapen_diagramak/klase_diagrama.drawio.pdf) (3 orri bektorial).
- **7. C# & Java OOP + Git commit-ak:** ⚠️ **Partzialki beteta**
  - C# eta Java aplikazio guztiak OOP printzipioekin (herentzia `BaseAdminKontrolagailua` / `BaseTpvForm`, interfazeak `ApiKontratua` / `IApiService`, MVC) garatuta daude eta GitHub-en igota.
  - **Falta dena:** `git shortlog -sn --all` komandoak **egile bakar bat** erakusten du (`610 Ander Urien Goierri`). Entrega aurretik, **taldeko beste partaideek ere beren GitHub kontuetatik commit-ak egin eta igo beharko dituzte** errepositorioan.
- **8. Diseinu sistema + Nielsen eta Gestalt:** ✅ **Beteta**
  - [T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/komunak/desktop_javafx_core/UI_UX_diseinua_koloreak_figma/T1_Jatetxea_Diseinu_Sistema_eta_Koloreak.pdf) eta [interfaze_garapena_txostena.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/interfaze_garapena/interfaze_garapena_txostena.md) (10. atala: Nielsen-en 5 heuristiko; 11. atala: Gestalt-en 4 arau). _(Gomendioa: `interfaze_garapena_txostena.md` ere PDFra esportatzea entrega ofizialerako)._

---

### 9, 10, 11, 12 & 13. Datu Atzipena: TPV .NET, MySQL, API NHibernate, Transakzioak eta Konkurrentzia (`DA - Ander`)

- **Egoera:** ✅ **5/5 Beteta**
- **Ebidentzia:**
  - **TPV Visual .NET (GitHub):** [desktop_tpv_csharp](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/zerbitzari_langileak/desktop_tpv_csharp) (`.NET 10.0-windows`).
  - **MySQL Server + Hibernate bat-etortzea:** MySQL 8.4 (`192.168.10.5:3306`, `jatetxea_db`) eta [backend_rest_api_csharp/Mappings](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/backend_rest_api_csharp/Mappings) (`17` FluentNHibernate mapeo) guztiz sinkronizatuta (`Healthy`).
  - **API NHibernate:** [NHibernateHelper.cs](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/backend_rest_api_csharp/Data/NHibernateHelper.cs), [MySqlConnectorDriver.cs](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/admin/backend_rest_api_csharp/Data/MySqlConnectorDriver.cs), `OinarrizkoRepository.cs` eta 15 kontroladore.
  - **Transakzioen zerrenda eta Konkurrentzi kontrola:** [nhibernate_migrazioa_eta_transakzioak.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/datu_atzipena/nhibernate_migrazioa_eta_transakzioak.md) (5., 6. eta 7. atalak, kontroladore eta lerro-erreferentziekin, `ReadCommitted` + `LockMode.Upgrade` eta 9 konkurrentzia-egoera) eta [T1_jatetxea_erronka_balidazioak_transakzioak.pdf](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/04_dokumentazioa/espezifikazioak/T1_jatetxea_erronka_balidazioak_transakzioak.pdf).

---

### 14. OPNsense Segurtasuna (`Z - Estebe`)

- **Egoera:** ✅ **Beteta**
- **Ebidentzia:**
  - **LAN → Internet:** Baimenduta (`PASS`).
  - **DMZ → Internet:** Baimenduta (`PASS`, DNS/HTTP/HTTPS).
  - **LAN → DMZ:** Baimenduta (`PASS` — SSH `:22`, Web `:80`, API `:5050`, Odoo `:8070`).
  - **DMZ → LAN:** **Zero-Trust `BLOCK`** salbuespen estuarekin: `192.168.20.10/32 → 192.168.10.5/32` TCP `3306` (MySQL) eta `53` (DNS) soilik `PASS`.
  - Justifikazio teknikoa [02_opnsense_suebakia_eta_segurtasun_matrizea.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/02_azpiegitura_birtuala/erronka_egitura/doc/02_opnsense_suebakia_eta_segurtasun_matrizea.md) eta [sare_fisikoaren_azterketa.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/03_laborategi_fisikoa/sare_fisikoaren_azterketa.md) dokumentuetan jasota.

---

### 15. Wi-Fi instalatu (`IS - Estebe`)

- **Egoera:** ✅ **Beteta (2026-12-02)**
- **Ebidentzia:** **Cisco Linksys WRT160N V2** sarbide-puntua DMZ (`VLAN 20`, `192.168.20.0/24`) sarean Layer-2 Access Point moduan konfiguratuta eta egiaztatuta dago, eta dokumentazioa Word formatuan sortuta dago argazki eta taula guztiekin: [wifi_ap_dmz_dokumentazioa.docx](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/03_laborategi_fisikoa/wifi_ap_dmz_dokumentazioa.docx) (eta [wifi_ap_dmz_dokumentazioa.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/03_laborategi_fisikoa/wifi_ap_dmz_dokumentazioa.md)).

---

### 16. Erabiltzailearen PCa — Win 11 birtualizatua (`SI - Estebe`)

- **Egoera:** ✅ **Beteta**
- **Ebidentzia (`Erronka-Windows11-Pro` / `WINDOWS11PRO1T`, `192.168.10.10` DHCP bidez):**
  - **MS Office:** Microsoft 365 Apps (`WINWORD.EXE`) instalatuta ✅
  - **LibreOffice:** `26.8.3` (`soffice.exe`) instalatuta ✅
  - **Konprimitzaileak:** 7-Zip `24.09` eta WinRAR `7.23` instalatuta ✅
  - **Berreskuratze puntuak:** Windows System Restore `#1 — 1T_Jatetxea_AD_Apps_2FA` + VirtualBox snapshot `Virtual_intlan_AD_2FA_Apps` ✅
  - **Antivirusa:** Windows Defender aktibo eta sinadurak eguneratuta ✅
  - **Doble factor de autentificación (2FA):** **multiOTP Credential Provider `5.10.4.1`** (TOTP 6 digitu, RFC 6238) instalatuta eta `JATETXEA` domeinuko erabiltzaileetan probatuta ✅ ([ActiveDirectory_Windows11Pro_konfigurazioa.md](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/sistema_informatikoak_zibersegurtasuna/ActiveDirectory_Windows11Pro_konfigurazioa.md)).

---

### 17. Segurtasun politika — Word-en entregatuta (`Z - Estebe`)

- **Egoera:** ✅ **Beteta (2026-12-02)**
- **Ebidentzia:** [1T_Jatetxea_Segurtasun_Politika.docx](file:///C:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/05_erronka_egin_beharrak/sistema_informatikoak_zibersegurtasuna/1T_Jatetxea_Segurtasun_Politika.docx) Word dokumentua sortu da 1T Jatetxea S.L.-ren benetako azpiegitura eta neurriekin (CIA triada, 6 OU/7 talde/15 langile rolak, AD/GPO/SMB ABE/multiOTP 2FA, OPNsense Zero-Trust VLANak, Defender + ClamAV, MySQL/System Restore/OPNsense babeskopiak, eta DBEO/RGPD + 72h AEPD jakinarazpena).

---

## 3. Mugarria %100ean Ixteko Lehentasunezko Ekintza-Zerrenda

1. **[3. puntua — PZP ❌]** Sortu **Java** txat aplikazioa (`ServerSocket`/`Socket` + hariak `Thread`) + dokumentazioa (azalpena, kodea, pantaila-kapturak).
2. **[2. puntua — MP IE1 ❌]** Sortu **Gailu mugikorretarako garapen-teknologien** dokumentu digitala (konparaketa eta ebaluazioa).
3. ~~**[17. puntua — Z]** Sortu **1T Jatetxea — Segurtasun Politika** Word (`.docx`) dokumentua.~~ ✅ **Eginda (2026-12-02)**
4. ~~**[15. puntua — IS]** Esportatu `03_laborategi_fisikoa/wifi_ap_dmz_dokumentazioa.md` **Word (`.docx`)** formatura.~~ ✅ **Eginda (2026-12-02)**
5. **[7. puntua — IG ⚠️]** Taldekide guztiek egin eta igo ditzatela gutxienez commit batzuk GitHub-eko errepositorioan.
6. **[1. puntua — MP IE2]** Bete `[Zure Izena / Bikotearen Izenak]` lerroa `zerbitzaria_komandera_android/README.md`-n.
