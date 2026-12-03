# Txat Aplikazioa (JavaFX + Socket-ak + Hariak) — Diseinu eta Arkitektura Dokumentazioa

> **Proiektua:** 1T Jatetxea Erronka — PZP (Programazio eta Zerbitzu Prozesuak - Joseba)  
> **Teknologia:** Java 17+, JavaFX 21, SceneBuilder (FXML + CSS), TCP Socket-ak, Hari anitzak (`ExecutorService` / `Thread`)  
> **Egoera:** Diseinu eta zehaztapen dokumentua (garapena faseka egingo da)

---

## 1. Helburua eta Eskakizunak

`doc` karpetako irudietan ([txat_app.png](txat_app.png) eta [txat_app_1_0.png](txat_app_1_0.png)) jasotako PZP irakasgaiko eskakizunak eta proiektuaren behar operatiboak betetzeko sortuko da aplikazio hau:

1. **Java + Hariak + Socket-ak:** Komunikazio guztia TCP socket bidez eta hari anitzeko (*multithreaded*) zerbitzari-bezero arkitektura batekin eraikiko da.
2. **TPV eta Tabletekin bateragarritasuna (Txat Aplikazioa 1.0):** Protokoloa JSON sinple eta estandarra izango da TCP gainean (NDJSON), edozein TPV, mahaigaineko PC edo tabletatik arazorik gabe konektatu ahal izateko.
3. **Bi bertsio / modu bakar batean:**
   - **Bertsio Irekia (Sareko Txat Irekia — WhatsApp modukoa):** Sareko edozein erabiltzailek bere **telefono zenbakia** sartuta beste edozeinekin hitz egiteko.
   - **1T Jatetxea Bertsioa (Barne Komunikazio Korporatiboa):** Jatetxeko langile guztientzat, **Talde Orokorrarekin**, **4 sail-kanalekin** eta **1-1 elkarrizketa pribatuekin**.
4. **Diseinu modernoa, azkarra eta profesionala:** **SceneBuilder** bidez diseinatutako FXML pantailak, CSS modernoarekin (modu iluna eta argia, burbuila garbiak, Ikonli ikono bektorialak, ukipen-pantailarako/TPVrako egokia).
5. **Dokumentazioa eta Demoa:** Azalpen teknikoa, kodearen egitura, pantaila-kapturak eta zuzeneko funtzionamendu-froga prest edukitzeko pentsatua.

---

## 2. Aplikazioaren Bi Bertsioak (Modu Duala)

Aplikazioa abiaraztean, erabiltzaileak hasierako pantailan aukeratuko du zein modutan sartu nahi duen (eta behar izanez gero, zerbitzari lokala klik bakarrean abiarazi ahal izango du probak edo demoak egiteko).

### 2.1. Bertsio Irekia (*Txat Irekia* — WhatsApp estilokoa)

Sare lokalean (LAN) edo konfiguratutako IP/portuan konektatutako edozein pertsonak erabil dezakeen txat irekia:

- **Identifikazioa:** Erabiltzaileak bere **telefono zenbakia** (adib. `+34 688 11 22 33` edo `688112233`) eta **erakusteko izena** (ezizena) sartzen ditu.
- **Kontaktuak eta bilaketa:**
  - Konektatutako erabiltzaileen zerrenda denbora errealean ikus daiteke.
  - Telefono zenbaki zehatz bat sartuta elkarrizketa pribatu berri bat has daiteke zuzenean.
  - Bilaketa-barra azkarra (izenez edo telefono zenbakiz filtratzeko).
- **Elkarrizketak:**
  - **1-1 txat pribatuak** bi telefono zenbakiren artean.
  - **Sareko Gela Irekia (`# Publikoa`)** (aukerakoa): konektatutako guztiekin hitz egiteko.
- **WhatsApp estiloko xehetasunak:**
  - Mezu-burbuilak (bidalitakoak eskuinean, jasotakoak ezkerrean), ordua (`HH:mm`), bidalketa/jasotze markak (`✓` / `✓✓`).
  - Linean (`Online`) / Deskonektatuta egoera-adierazlea eta irakurri gabeko mezuen kontagailua (*badge*).
  - *"Idazten ari da..."* adierazlea denbora errealean.

### 2.2. 1T Jatetxea Bertsioa (*1T Barne Txata*)

1T Jatetxeko langile guztien barne komunikaziorako egokitua, `jatetxea_db` datu-baseko `langileak` taularekin guztiz lerrokatuta (eta MySQL erabilgarri ez badago, demo/offline autentifikazio moduarekin).

#### Autentifikazioa
- Langileak bere `erabiltzailea` eta `pasahitza` sartzen ditu (BCrypt egiaztapena `langileak` taularen aurka).
- Sistemak automatikoki kargatzen ditu langilearen **izena, abizena, rola, saila eta kargua**.

#### Taldeak eta Sailen Antolaketa

| Kanala / Taldea | Identifikatzailea | Nork du sarbidea? | Helburua |
| :--- | :--- | :--- | :--- |
| **Talde Orokorra** | `OROKORRA` | **Langile guztiak** | Abisu orokorrak, txanda-aldaketak, eguneko platerak, koordinazio globala. |
| **Admin / Kudeatzaileak** | `ADMIN_KUDEATZAILEAK` | `AdminIT`, `Admin`, `Kudeatzailea` (`Sistemak_IT` + `Zuzendaritza`) | Kudeaketa, gorabehera teknikoak, TPV/sareko abisuak, zuzendaritza. |
| **Zerbitzariak (Barra + Jantokia)** | `ZERBITZARIAK` | `Zerbitzaria`, `Barrakoa` (`Jantokia` + `Barra`) + Admin/Kudeatzaileak | Mahaien egoera, edari-eskaerak, jantokiko eta barrako koordinazio azkarra. |
| **Sukaldariak** | `SUKALDARIAK` | `Sukaldaria` (`Sukaldea`) + Admin/Kudeatzaileak | Komandak, plateren prestaketa, alergenoak, sukaldeko stock alertak. |
| **Biltegikoak** | `BILTEGIKOAK` | `Biltegikoa` (`Biltegia`) + Admin/Kudeatzaileak | Lehengaien stock baxua, hornitzaileen bidalketak, eskaerak. |
| **1-1 Elkarrizketa Pribatuak** | `DM:<id1>:<id2>` | **Edozein bi langile** | Edozein lankiderekin bakarka hitz egiteko elkarrizketa pribatua. |

> **Oharra baimenei buruz:** Langile bakoitzak bere saila eta Talde Orokorra ikusiko ditu beti; `AdminIT` eta `Kudeatzailea` rolek sail guztietako kanaletara sarbidea izango dute jatetxe osoa koordinatzeko. Gainera, edozein langilek beste edozein lankideri **mezu pribatua (1-1)** bidali ahal izango dio.

---

## 3. Arkitektura Teknikoa (Hariak eta Socket-ak)

Aplikazioa **Bezero-Zerbitzari (Client-Server)** arkitekturan oinarritzen da, TCP socket-ekin (`java.net.ServerSocket` eta `java.net.Socket`).

```mermaid
flowchart LR
    subgraph Clients["Bezeroak (JavaFX / TPV / Tablet)"]
        C1["Bezeroa 1 (JavaFX - 1T)"]
        C2["Bezeroa 2 (JavaFX - Irekia)"]
        C3["Bezeroa N (TPV / Tablet)"]
    end

    subgraph Server["TxatZerbitzaria (TCP :5555)"]
        SS["ServerSocket.accept()"]
        TP["ExecutorService (Thread Pool)"]
        H1["ClientHandler Haria #1"]
        H2["ClientHandler Haria #2"]
        HN["ClientHandler Haria #N"]
        RM["Session & Room Manager\n(ConcurrentHashMap)"]
        DB[("MySQL jatetxea_db\n(edo JSON historiala)")]
    end

    C1 <-->|"TCP / NDJSON"| H1
    C2 <-->|"TCP / NDJSON"| H2
    C3 <-->|"TCP / NDJSON"| HN
    SS --> TP
    TP --> H1 & H2 & HN
    H1 & H2 & HN <--> RM
    RM <--> DB
```

### 3.1. Harien Kudeaketa (*Concurrency & Thread-Safety*)

1. **Zerbitzarian (`TxatZerbitzaria`):**
   - **Hari nagusia (`Accept Thread`):** `ServerSocket.accept()` buklean entzuten dago konexio berriak jasotzeko.
   - **Hari-multzoa (`ExecutorService`):** Bezero berri bakoitzeko `ClientHandler` (`Runnable`) bat exekutatzen da bere hari propioan, bezero batek besteak blokeatu ez ditzan.
   - **Datu-egitura seguruak (`Thread-Safe`):** `ConcurrentHashMap` erabiliko da konektatutako bezeroak (`sessionId -> ClientHandler`), gelak (`roomId -> Set<ClientHandler>`) eta moduak (`OPEN` vs `JATETXEA_1T`) kudeatzeko.
   - **Mezu-bidalketa sinkronizatua:** Bezero bakoitzaren `PrintWriter` / `OutputStream` idazketak blokeo seguruarekin (`synchronized`) babestuko dira paketeak ez nahasteko.

2. **Bezeroan (`TxatBezeroa` + JavaFX):**
   - **JavaFX Application Thread:** UI-a soilik hari honetatik eguneratzen da. Sareko eragiketak **inoiz ez** dira UI haritik egingo (aplikazioa ez izozteko).
   - **Sareko irakurketa-haria (`SocketListenerThread`):** Atzeko planoan (`daemon thread`) zerbitzaritik datozen JSON lerroak irakurtzen ditu etengabe, eta UI-a eguneratzeko `Platform.runLater(...)` erabiltzen du.
   - **Bidalketa asinkronoa:** Mezuak atzeko planoko hari/ilara arin batetik bidaltzen dira erantzun-denbora azkarra bermatzeko.

### 3.2. Zerbitzariaren Bi Exekuzio Aukerak
- **Zerbitzari Independentea (*Standalone*):** Terminaletik edo zerbitzari-makinatik abiaraz daiteke (`TxatZerbitzariaMain`), TPV eta tablet guztiak bertara konektatzeko.
- **Zerbitzari Integratua (Demo / Proba modua):** JavaFX aplikazioaren hasierako pantailatik bertatik "Zerbitzaria abiarazi" botoiarekin aktibatu ahal izango da, makina bakarrean hainbat leiho ireki eta dena berehala probatzeko.

---

## 4. Komunikazio Protokoloa (NDJSON over TCP)

TCP konexioan zehar, mezu bakoitza **lerro bakarreko JSON objektu bat** izango da (`\n` amaierarekin, *Newline-Delimited JSON* — UTF-8). Horrek debug-a errazten du eta beste plataforma batzuetatik (Android/C#/Python) konektatzea oso sinple bihurtzen du.

### 4.1. Paketearen Egitura Orokorra

```json
{
  "type": "MSG_GROUP",
  "mode": "JATETXEA_1T",
  "senderId": "ainhoa_chef",
  "senderName": "Ainhoa Goikoetxea",
  "senderRole": "Sukaldaria",
  "targetId": "SUKALDARIAK",
  "content": "3. mahaiko txuleta prest dago, atera dezakezue!",
  "timestamp": "2026-12-02T20:15:30",
  "messageId": "msg-9f8a7b6c"
}
```

### 4.2. Mezu Motak (`PacketType`)

| Mota (`type`) | Norabidea | Deskribapena |
| :--- | :--- | :--- |
| `AUTH_OPEN` | Bezeroa → Zerbitzaria | Bertsio Irekiko saio-hasiera (`phone`, `displayName`, `avatarColor`). |
| `AUTH_1T` | Bezeroa → Zerbitzaria | 1T Jatetxea saio-hasiera (`username`, `password`). |
| `AUTH_OK` | Zerbitzaria → Bezeroa | Saioa onartua + erabiltzailearen datuak + baimendutako gelak. |
| `AUTH_ERROR` | Zerbitzaria → Bezeroa | Kredentzial okerrak edo telefonoa dagoeneko erabiltzen ari da. |
| `MSG_GROUP` | Bi norabideak | Talde/sail batera bidalitako mezua (`targetId` = gela-kodea). |
| `MSG_PRIVATE` | Bi norabideak | 1-1 mezu pribatua (`targetId` = hartzailearen IDa / telefonoa). |
| `USER_LIST` | Zerbitzaria → Bezeroa | Konektatutako eta erregistratutako erabiltzaileen zerrenda eguneratua. |
| `HISTORY_REQ` | Bezeroa → Zerbitzaria | Elkarrizketa baten aurreko mezuak eskatzea. |
| `HISTORY_RES` | Zerbitzaria → Bezeroa | Eskatutako elkarrizketaren mezu-historiala (JSON array). |
| `TYPING` | Bi norabideak | Erabiltzaile bat idazten ari dela jakinaraztea. |
| `READ_RECEIPT` | Bi norabideak | Mezua irakurrita dagoela berrestea (`✓✓`). |
| `SYSTEM_NOTICE` | Zerbitzaria → Bezeroa | Sarrera/irteera edo sistemako oharra. |
| `PING` / `PONG` | Bi norabideak | Konexioa bizirik dagoela egiaztatzea (*keep-alive*). |
| `DISCONNECT` | Bezeroa → Zerbitzaria | Saioa txukun ixtea. |

---

## 5. UI / UX Diseinua eta SceneBuilder Egitura

Diseinu guztiak **SceneBuilder** erabiliz editatzeko eta mantentzeko moduan egituratuko dira (FXML garbiak + kanpoko CSS fitxategiak, kodean estilo inline-ak saihestuz).

### 5.1. Estilo Bisuala eta Diseinu Sistema (Modernoa & Profesionala)

- **Gai duala (Dark Mode lehenetsia + Light Mode botoia):**
  - **Dark Mode:** Atzealde sakon garbia (`#0F172A` / `#111827`), panel sekundarioak (`#1E293B`), ertz sotilak (`#334155`), testu kontrastatua (`#F8FAFC` / `#94A3B8`).
  - **Light Mode:** Atzealde leuna (`#F8FAFC`), panel zuriak (`#FFFFFF`), ertz gris argiak (`#E2E8F0`), testu iluna (`#0F172A`).
- **Identitate-koloreak moduaren arabera:**
  - **Bertsio Irekia (WhatsApp inspirazioa):** Esmeralda modernoa (`#10B981` / `#059669`) norberaren burbuiletan eta botoi nagusietan.
  - **1T Jatetxea Bertsioa:** Anbar/Terrakota dotorea (`#D97706` / `#B45309`) edo Indigo korporatiboa (`#4F46E5`), sail bakoitzak bere etiketa-kolore bereizgarria duelarik:
    - `Orokorra`: `#3B82F6` (Urdina)
    - `Admin / Kudeatzaileak`: `#8B5CF6` (Morea)
    - `Zerbitzariak (Barra + Jantokia)`: `#10B981` (Berdea)
    - `Sukaldariak`: `#F59E0B` (Laranja/Anbar)
    - `Biltegikoak`: `#06B6D4` (Ziana)
- **Tipografia eta Osagaiak:**
  - Letra-tipoa: `Segoe UI` / `Inter` / `System`, irakurgarritasun handiko tamainekin (`13px-14px` mezuak, `16px-18px` izenburuak).
  - Burbuilak ertz biribilduekin (`14px`), itzal leunarekin (`dropshadow`), avatar zirkularrekin (inizialak + kolore automatikoa).
  - Ikonoak: **Ikonli** (`FontAwesome5` / `MaterialDesign2`) — ikono garbi eta bektorialak, emoji-en menpekotasunik gabe.
  - **TPV / Tablet egokitzapena:** Botoiak gutxienez `38px-44px` altuerakoak ukipen-pantailan erraz sakatzeko; `BorderPane` eta `VBox/HBox` malguak leiho-tamaina ezberdinetara egokitzeko.

### 5.2. Pantailen Mapa (FXML Fitxategiak SceneBuilder-erako)

```text
src/main/resources/java_fx/txataplikazioa/
├── fxml/
│   ├── mode-select-view.fxml      # 1. Hasierako pantaila: Bertsio Irekia vs 1T Jatetxea + Zerbitzari konfigurazioa
│   ├── login-open-view.fxml       # 2A. Bertsio Irekia: Telefono zenbakia + Izena + Sartu
│   ├── login-1t-view.fxml         # 2B. 1T Jatetxea: Erabiltzailea + Pasahitza + Rol/Demo laguntza
│   ├── chat-main-view.fxml        # 3. Txat leiho nagusia (Bi bertsioek partekatzen duten UI dinamikoa)
│   └── components/
│       ├── chat-list-item.fxml    # Ezkerreko zerrendako elementua (Avatar, izena, azken mezua, ordua, badge)
│       └── message-bubble.fxml    # Mezu-burbuila (igorlea, rola, testua, ordua, egoera-ikonoa)
└── css/
    ├── base.css                   # Oinarrizko tipografia, tartekatzeak, scrollbar modernoak
    ├── theme-dark.css             # Modu iluneko kolore-aldagaiak
    ├── theme-light.css            # Modu argiko kolore-aldagaiak
    └── chat-components.css        # Burbuilak, txapak (badges), botoiak, input-ak
```

### 5.3. Leiho Nagusiaren Egitura (`chat-main-view.fxml`)

```text
+---------------------------------------------------------------------------------+
| [GOIBURU GLOBALA]  1T Txat / Txat Irekia | Konexioa: ● Konektatuta | ☀/🌙 | Irten |
+-------------------------+-------------------------------------------------------+
| EZKERREKO BARRA (300px) | ELKARRIZKETA GUNEA (Malgua)                           |
|                         | +---------------------------------------------------+ |
| [Nire Profila + Egoera] | | [Avatar] # Sukaldariak  (2 online)       [Info]   | |
| [🔍 Bilatu txata/tel..] | +---------------------------------------------------+ |
|                         | |                                                   | |
| --- TALDEAK / SAILAK -- | |  [Ainhoa · Sukaldaria]                            | |
| # Orokorra          [3] | |  ┌─────────────────────────────────┐              | |
| # Admin / Kudeatz.      | |  │ 4. mahaiko bakailaoa atera!     │ 20:14        | |
| # Zerbitzariak          | |  └─────────────────────────────────┘              | |
| # Sukaldariak       [1] | |                                                   | |
| # Biltegikoak           | |                  ┌──────────────────────────────┐ | |
|                         | |            20:15 │ Banoa berehala!           ✓✓ │ | |
| --- 1-1 PRIBATUAK ----- | |                  └──────────────────────────────┘ | |
| ● Mikel Arregi          | |                                                   | |
| ● Kepa Aldasoro     [2] | |  Eneko idazten ari da...                          | |
| ○ Maite Zabaleta        | +---------------------------------------------------+ |
|                         | | [Idatzi mezua hemen...                  ] [Bidali]| |
+-------------------------+-------------------------------------------------------+
```

- **Bertsio Irekian:** Ezkerreko barran **"Txat berria (+ Telefonoa)"** botoia agertuko da, edozein telefono zenbakirekin elkarrizketa abiarazteko, eta 1T sail-taldeen ordez `# Publikoa` (aukerakoa) eta **Kontaktuak / Elkarrizketak** agertuko dira.

---

## 6. Proiektuaren Pakete-Egitura eta Mendekotasunak

### 6.1. Java Paketeen Antolaketa

```text
src/main/java/
├── module-info.java
└── java_fx/txataplikazioa/
    ├── Launcher.java                 # Sarrera-puntua (JavaFX modularra arazorik gabe abiarazteko)
    ├── TxatApplication.java          # JavaFX Application nagusia (pantaila-kudeaketa eta CSS karga)
    ├── model/
    │   ├── AppMode.java              # Enum: OPEN, JATETXEA_1T
    │   ├── Department.java           # Enum: OROKORRA, ADMIN_KUDEATZAILEAK, ZERBITZARIAK, SUKALDARIAK, BILTEGIKOAK
    │   ├── User.java                 # Erabiltzailea (id, izena, telefonoa, rola, saila, online, avatarColor)
    │   ├── ChatRoom.java             # Elkarrizketa / Gela (id, izena, mota: GROUP/PRIVATE, unreadCount)
    │   └── ChatMessage.java          # Mezua (id, igorlea, hartzailea, edukia, data/ordua, egoera)
    ├── protocol/
    │   ├── PacketType.java           # Protokoloko mezu-motak
    │   ├── Packet.java               # JSON bidez serializatzen den paketea
    │   └── JsonCodec.java            # Gson serializazio/deserializazio laguntzailea
    ├── server/
    │   ├── TxatZerbitzariaMain.java  # Zerbitzaria kontsolatik independente abiarazteko
    │   ├── TxatZerbitzaria.java      # ServerSocket + ExecutorService + saio/gela kudeaketa
    │   ├── ClientHandler.java        # Bezero bakoitzeko haria (TCP irakurketa/idazketa + routing)
    │   └── RoomManager.java          # Gelak, baimenak eta mezuen bideratzea (Thread-Safe)
    ├── client/
    │   ├── TxatBezeroa.java          # Bezeroaren TCP socket-a + irakurketa-hari dedikatua
    │   └── MessageListener.java      # Interfazea/Callback-ak UI-ra gertaerak bidaltzeko
    ├── service/
    │   ├── AuthService.java          # 1T Jatetxea autentifikazioa (MySQL BCrypt + Demo fallback)
    │   ├── DatabaseConfig.java       # MySQL konexio-konfigurazioa (jatetxea_db)
    │   └── HistoryService.java       # Mezu-historialaren gordetzea (MySQL txat_mezuak + tokiko JSON)
    ├── controller/
    │   ├── ModeSelectController.java
    │   ├── LoginOpenController.java
    │   ├── Login1TController.java
    │   ├── ChatMainController.java
    │   ├── ChatListItemController.java
    │   └── MessageBubbleController.java
    └── util/
        ├── SceneManager.java         # Pantaila-aldaketak eta gai-aldaketa (Dark/Light)
        ├── AvatarUtil.java           # Inizialak eta kolore harmonikoak sortzeko
        └── ValidationUtil.java       # Telefono zenbaki, IP eta portu balidazioak
```

### 6.2. `pom.xml` Eguneraketak (1. Fasean egitekoa)

Uneko `pom.xml` fitxategian `maven-compiler-plugin` 8 bertsioan dago konfiguratuta, baina proiektuak JavaFX 21 eta `module-info.java` erabiltzen ditu (eta sisteman JDK 17 dago instalatuta). Beraz, honako eguneraketak egingo dira:

- **Java konpiladorea:** `<release>17</release>` (JDK 17 bateragarritasun osoa).
- **JSON (`com.google.code.gson:gson`):** TCP protokoloaren serializazio azkar eta garbirako.
- **Ikonli ikono-paketeak:** `ikonli-fontawesome5-pack` (edo `ikonli-materialdesign2-pack`) UI-ko ikono modernoetarako.
- **Datu-basea eta segurtasuna (1T Jatetxea):** `com.mysql:mysql-connector-j` eta `org.mindrot:jbcrypt` (`langileak` taulako BCrypt hash-ak egiaztatzeko).

---

## 7. Datuen Iraunkortasuna eta `jatetxea_db` Integrazioa

1. **1T Jatetxea Moduan:**
   - **Erabiltzaileak:** `jatetxea_db.langileak` taulatik irakurtzen dira (`aktibo = 1 AND txata_aktibo = 1 AND ezabatua = 0`).
   - **Mezuen historiala:** `txat_mezuak` taulan gordetzen da talde-komunikazioa (eta 1-1 mezu pribatuetarako `gela` eremuan `DM:<id_txikia>:<id_handia>` formatua erabil daiteke, taularen egitura hautsi gabe!).
   - **Fallback / Demo modua:** MySQL zerbitzaria martxan ez badago (adibidez, klaseko aurkezpen batean edo proba azkarrean), aplikazioak `02_hasierako_datuak.sql`-eko 15 langile errealen profilak memorian kargatuko ditu automatikoki, akatsik eman gabe funtzionatzeko.
2. **Bertsio Irekian:**
   - Mezuen historiala zerbitzariaren memorian eta tokiko JSON fitxategi batean (`data/open_chat_history.json`) gordeko da, berriz konektatzean azken elkarrizketak berreskuratu ahal izateko.

---

## 8. Garapen Plana (Faseka)

Pixkanaka, ordenatuta eta urrats bakoitza probatuz garatuko dugu:

| Fasea | Edukia | Emaitza / Egiaztapena |
| :--- | :--- | :--- |
| **1. Fasea** | `pom.xml` eta `module-info.java` prestatu (Java 17, Gson, Ikonli, MySQL, BCrypt) + pakete-egitura sortu. | `mvn clean compile` akatsik gabe. |
| **2. Fasea** | Domeinu-ereduak (`model/`) eta TCP JSON protokoloa (`protocol/`) sortu. | Unitate-probak JSON serializazio/deserializazioan. |
| **3. Fasea** | **TCP Socket Zerbitzari Multi-haria** (`server/`): `TxatZerbitzaria`, `ClientHandler`, `RoomManager`, `AuthService` (MySQL + Demo fallback), `HistoryService`. | Zerbitzaria abiarazi eta portu 5555-ean entzuten frogatu. |
| **4. Fasea** | **Bezeroaren Sare-geruza** (`client/`): `TxatBezeroa`, irakurketa-haria eta gertaeren entzuleak. | Bi bezero programatikoki konektatu eta mezuak trukatu. |
| **5. Fasea** | **SceneBuilder FXML + CSS Diseinu Modernoa:** `mode-select`, `login-open`, `login-1t`, `chat-main`, `message-bubble`, `chat-list-item` + Dark/Light CSS gaiak. | SceneBuilder-en irekigarriak eta bisualki ikusgarriak. |
| **6. Fasea** | **Kontroladoreen Integrazio Osoa:** Bertsio Irekia (telefono bidezko 1-1 txatak, kontaktuak) + 1T Jatetxea (Orokorra, 4 sailak, 1-1 pribatuak, typing, unread badges). | Hainbat leiho irekita zuzeneko txat osoa bi moduetan. |
| **7. Fasea** | **Probak, TPV/Tablet Balidazioa eta PZP Dokumentazio Finala:** Sareko probak (LAN IP bidez), pantaila-kapturak eta azken memoria prestatu. | Zuzeneko demoa eta PZP entrega prest. |

---

## 9. Hurrengo Urratsa

Dokumentu hau berrikusi eta onartu ondoren, **1. Fasearekin** hasiko gara: `pom.xml` eta `module-info.java` eguneratu eta proiektuaren oinarrizko pakete-egitura sortu.
