# 1T Jatetxea TPV (C# WinForms) — Panel Moten Azterketa eta `FormNagusia` Arkitektura

Dokumentu honek [WinForms_interfaze_moldagarriak.pdf](../../WinForms_interfaze_moldagarriak.pdf) gida ofizialean oinarrituta **Zerbitzarien TPV** (`01_aplikazioak/zerbitzari_langileak/desktop_tpv_csharp`) aplikazioan erabilitako Windows Forms kontenedore eta panel mota guztiak zerrendatzen eta azaltzen ditu, bista bakoitzaren pantailazoekin eta **`FormNagusia`** leiho nagusi bakarraren arkitekturarekin.

---

## 1. Oinarri Moldagarriak (`WinForms_interfaze_moldagarriak.pdf`)

Gidaren arabera, pantaila-tamaina eta DPI desberdinetara (% 100, % 125, % 150) egokitzen diren interfazeak sortzeko, koordenatu finkoak (`Location` / `Size` estatikoak) saihestu eta arau hauek aplikatzen dira:

| Mekanismoa | Funtzioa | Adibidea TPVan |
| :--- | :--- | :--- |
| **`Dock`** | Kontrola gurasoaren ertz batera itsasten du (`Top`, `Bottom`, `Left`, `Right`, `Fill`). Z-ordenaren atzetik aurrera kalkulatzen da. | `menuStrip` (`Top`), `statusStrip` (`Bottom`), `pnlEdukia` (`Fill`). |
| **`Anchor`** | Kontrolak gurasoaren ertzetara duen distantzia mantentzen du (`Left \| Right`, `None` zentratzeko). | `LoginForm`-en `pnlCard` (`Anchor = None` 3×3 sareta erdian). |
| **`AutoSize` + `MinimumSize`** | Kontrolaren edo panelaren tamaina edukiaren eta DPIaren arabera egokitzen du, testua moztea saihestuz. | `pnlTopBar`, `pnlHeader`, `pnlTabStrip` eta ekintza-botoiak. |
| **`Margin` eta `Padding`** | `Margin`: kanpoko tartea; `Padding`: edukiontziaren barruko tartea. | Txartelen arteko tarteak `FlowLayoutPanel`-ean. |
| **`AutoScaleMode.Dpi`** | `Program.cs`-n `HighDpiMode.PerMonitorV2` eta formularioetan `96F` DPI oinarria. | `BaseTpvForm` eta `FormNagusia`. |

---

## 2. TPV Aplikazioan Erabilitako Panel eta Kontenedore Motak

| Kontenedore / Panel Mota | Zertarako erabiltzen da | Non dagoen TPVan | Propietate Gakoak |
| :--- | :--- | :--- | :--- |
| **`Panel`** | Oinarrizko kontenedorea: eremuak taldekatu, txartel biribilduak (`Paint`), ertzeko barrak eta `AutoScroll` edukiak hartzeko. | Bista guztietan (`pnlEdukia`, `pnlTopBar`, `pnlHeader`, `pnlCard`, `pnlTicketLines`, `pnlCenter`). | `Dock`, `Padding`, `BackColor`, `AutoScroll`, `AutoSize` |
| **`TableLayoutPanel`** | Zutabe eta errenkadetako sareta moldagarria (`Absolute`, `AutoSize`, `Percent`). Zentratzeko (3×3), goiburuetarako eta inprimakietarako. | `LoginForm` (`tblCenterGrid`, `tblCard`, `pnlKeypad`), `MahaiakForm` (`tblTopBar`), `ErreserbakForm`, `OrdainketaForm`, `TxataForm`, `ErreserbaBerriaModal`, `MahaikideakModal`. | `ColumnStyles`, `RowStyles`, `ColumnSpan`, `Dock`, `Anchor` |
| **`FlowLayoutPanel`** | Kontrolak fluxuan kokatzen ditu bata bestearen ondoan edo behean, lekurik ez dagoenean lerro-jauzia eginez (`WrapContents`). | `MahaiakForm` (`pnlMahaiak`, `pnlTabStrip`, `pnlProfile`), `EskaeraForm` (`pnlPlaterak`, `_pnlEdariAzpikategoriak`), `ErreserbakForm` (`_pnlMonthPills`, `_pnlTurnosContainer`). | `FlowDirection`, `WrapContents`, `AutoScroll`, `AutoSize` |
| **`SplitContainer`** | Bi panel (`Panel1`, `Panel2`) eta erabiltzaileak mugi dezakeen bereizlea (*Master-Detail* diseinurako). | `MahaiaXehetasunakForm`, `EskaeraForm`, `ErreserbakForm` (`splitMain`). | `Dock = Fill`, `FixedPanel`, `Panel1MinSize`, `Panel2MinSize`, `SplitterDistance` *(segurtasunez `Load`/`Resize`-n kalkulatuta)* |
| **`MenuStrip`** | Goiko nabigazio-barra (`Dock = Top`) laster-teklekin (`F5`, `F11`, `Ctrl+1..3`). | `FormNagusia` (`menuStrip`: *Fitxategia, Ikusi, Mahaiak, Erreserbak, Txata, Laguntza*). | `Dock = Top`, `MainMenuStrip`, `ShortcutKeys` |
| **`StatusStrip`** | Beheko egoera-barra (`Dock = Bottom`): uneko bista, erabiltzailea eta API helbidea. | `FormNagusia` (`statusStrip`: `lblStatusBista` `Spring = true`). | `Dock = Bottom`, `Spring = true` |

> **Ohar teknikoa (`SplitContainer`):** `.Designer.cs` fitxategian `Panel1MinSize`, `Panel2MinSize` eta `SplitterDistance` estatikoak jartzeak `InvalidOperationException` errorea eragin dezake leihoa txikia denean edo DPI eskalatzean. Horregatik, `ErreserbakForm`, `EskaeraForm` eta `MahaiaXehetasunakForm`-en `EgokituSplitMain()` metodoaren bidez kalkulatzen dira `Load` eta `Resize` gertaeretan.

---

## 3. Bista Bakoitzaren Azterketa eta Pantailazoak

### 3.1. `FormNagusia` (Leiho Nagusi Bakarra / *Shell*)
- **Fitxategiak:** [FormNagusia.cs](../../01_aplikazioak/zerbitzari_langileak/desktop_tpv_csharp/Forms/FormNagusia/FormNagusia.cs) · [FormNagusia.Designer.cs](../../01_aplikazioak/zerbitzari_langileak/desktop_tpv_csharp/Forms/FormNagusia/FormNagusia.Designer.cs)
- **Panelak:** `MenuStrip` (`Top`) + `StatusStrip` (`Bottom`) + `Panel` (`pnlEdukia`, `Dock = Fill`).
- **Abantaila:** Lehen pantaila bakoitzak (`MahaiakForm`, `EskaeraForm`, `MahaiaXehetasunakForm`, `ErreserbakForm`) leiho berri bat ireki eta aurrekoa ezkutatzen zuen. Orain, **`FormNagusia`** leiho bakarra dago saioa hasi ondoren: bistak `pnlEdukia` barruan txertatzen dira (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), eta `MahaiakForm` nahiz `ErreserbakForm` memorian **cacheatuta** mantentzen dira, pantaila-aldaketa berehalakoa eta fluidoa izateko.

### 3.2. `LoginForm` (Saio-hasiera eta PIN Teklatua)
- **Panelak:** `Panel` (`pnlTopBar`, `pnlCard`, `pnlAvatarHost`, `pnlPinDots`), `TableLayoutPanel` (`tblTopBar`, `tblCenterGrid` 3×3 zentratze-sareta, `tblCard`, `pnlKeypad` 3×4 zenbaki-sareta), `FlowLayoutPanel` (`pnlBrandGroup`).

![LoginForm diseinua](irudiak_tpv/01_login_diseinua.png)

### 3.3. `MahaiakForm` (Mahaien Mapa eta Guneak)
- **Panelak:** `Panel` (`pnlTopBar`, `pnlContent`, `pnlSectionHeader`), `TableLayoutPanel` (`tblTopBar`, `tblServerInfo`), `FlowLayoutPanel` (`pnlTabStrip` guneen fitxetarako, `pnlMahaiak` mahai-txartel moldagarrietarako, `pnlProfile`, `pnlBrandGroup`).

![MahaiakForm diseinua](irudiak_tpv/02_mahaiak_diseinua.png)

### 3.4. `MahaiaXehetasunakForm` (Mahaiaren Kontuak, Lerroak eta Sukaldera Bidalketa)
- **Panelak:** `SplitContainer` (`splitMain`: ezkerrean tiketa/kontuak, eskuinean laburpena eta ekintzak), `Panel` (`pnlTopBar`, `pnlTicketCard`, `pnlSummaryCard`, `pnlActions`), `TableLayoutPanel` (`tblTopBar`, `tblSummary`, `tblActions`), `FlowLayoutPanel` (`pnlEgoeraChanger`, `flowKontuFitxak`).
- **Portaera:** Edariak (`Urak`, `Freskagarriak`, `Ardoak`, `Kafeak`, etab.) ez dira kontatzen sukaldera bidaltzeko (`!IsEdaria(...)`), janari-platerak soilik bidaltzen dira.

![MahaiaXehetasunakForm diseinua](irudiak_tpv/03_xehetasunak_diseinua.png)

### 3.5. `EskaeraForm` (Komanda Berria / Produktuak Gehitzea)
- **Panelak:** `SplitContainer` (`splitMain`: ezkerrean kategoriak eta platerak, eskuinean karritoa), `FlowLayoutPanel` (`pnlKategoriak`, `_pnlEdariAzpikategoriak`, `pnlPlaterak`), `TableLayoutPanel` (`tblTopBar`, `tblLaburpena`), `Panel` (`pnlTopBar`, `pnlKarritoa`, `pnlLaburpena`).
- **Portaera:** Eskaera berria sortzean ez da mahaien pantailara itzultzen; zuzenean `MahaiaXehetasunakForm`-era pasatzen da `FormNagusia`-ren bidez, eskaera-lerroak ikusteko.

![EskaeraForm diseinua](irudiak_tpv/04_eskaera_diseinua.png)

### 3.6. `ErreserbakForm` eta `ErreserbaBerriaModal` (Egutegia eta Erreserbak)
- **Panelak (`ErreserbakForm`):** `SplitContainer` (`splitMain`), `TableLayoutPanel` (`tblHeader`, `tblMonthNav`, `pnlDayHeaders`, `_pnlDayGrid` 7×6 egutegia, `tblSelectedDayHeader`), `FlowLayoutPanel` (`pnlHeaderButtons`, `_pnlMonthPills`, `_pnlTurnosContainer`), `Panel` (`pnlHeader`, `pnlLeftCalendar`, `_pnlRightDetails`).
- **Panelak (`ErreserbaBerriaModal`):** `Panel` (`pnlHeader`, `pnlBody`, `pnlFooter`), `TableLayoutPanel` (`tblHeader`, `tblForm`), `FlowLayoutPanel` (`flowFooter`).

![ErreserbakForm diseinua](irudiak_tpv/05_erreserbak_diseinua.png)

### 3.7. `OrdainketaForm` eta `TiketIkusteaForm` (Kobrantza eta Tiketa)
- **Panelak (`OrdainketaForm`):** `Panel` (`pnlHeader`, `pnlBody`, `pnlFooter`), `TableLayoutPanel` (goiburua, zenbateko-txartelak, metodoak, diru-tekla azkarrak), `FlowLayoutPanel` (`flowQuickAmounts`, botoiak).
- **Panelak (`TiketIkusteaForm`):** `Panel`, `TableLayoutPanel`, `FlowLayoutPanel` (tiketaren aurrebista eta inprimaketa/deskarga ekintzak).

![OrdainketaForm diseinua](irudiak_tpv/06_ordainketa_diseinua.png)

![TiketIkusteaForm diseinua](irudiak_tpv/07_tiketa_diseinua.png)

### 3.8. Beste Modalak (`TxataForm`, `MahaikideakModal`, `OharraModal`) eta Egokitzapen Moldagarria
- **`TxataForm`:** `Panel` (`_pnlTop`, `_pnlCenter`, `_pnlBottom`) + `TableLayoutPanel` (`tblTop` 4 zutabe, `tblBottom` 2×2). TCP Socket (`:5555`) bidez konektatzen da eta `_cmbGela`-k `DropDownWidth` dinamikoa du.
- **`MahaikideakModal`:** `TableLayoutPanel` (4 instantzia: modalaren egitura eta pertsona-hautatzailea).
- **`OharraModal`:** `Panel` (2), `TableLayoutPanel` (3), `FlowLayoutPanel` (1).

![Tamaina txikiko egokitzapen moldagarria (800x500)](irudiak_tpv/08_responsive_800x500.png)

---

## 4. `FormNagusia`-ren Bidez Egindako Hobekuntzak

1. **Leiho bakarreko arkitektura (`Program.cs` → `LoginForm` → `FormNagusia`):** Saioa hasi ondoren `FormNagusia` irekitzen da eta bere `pnlEdukia` panelean kargatzen ditu bistak.
2. **Bisten cachea:** `MahaiakForm` eta `ErreserbakForm` behin bakarrik sortzen dira saio bakoitzean eta ezkutatu/erakutsi egiten dira (`Show()`/`Hide()`), horrela atzeko datuak freskatu bitartean UI-a berehala agertzen da, leiho-kliskatzerik (*flicker*) gabe.
3. **Nabigazio zentralizatua:** Goiko `MenuStrip`-ak (`&Fitxategia`, `&Ikusi`, `&Mahaiak`, `&Erreserbak`, `&Txata`, `&Laguntza`) edozein bistatik funtzionatzen du laster-teklekin (`F5`, `F11`, `Ctrl+1`, `Ctrl+2`, `Ctrl+3`).
