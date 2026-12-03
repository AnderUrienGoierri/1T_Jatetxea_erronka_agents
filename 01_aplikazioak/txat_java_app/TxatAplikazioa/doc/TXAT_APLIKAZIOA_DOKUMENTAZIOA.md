# 1T Jatetxea · Txat Aplikazioa (`TxatAplikazioa`) — Dokumentazio Teknikoa eta Erabilera Gida

> **Proiektua:** 1T Jatetxea Erronka — PZP (Programazio eta Zerbitzu Prozesuak) + Interfaze Garapena  
> **Kokapena:** `01_aplikazioak/txat_java_app/TxatAplikazioa`  
> **Teknologiak:** Java 17, JavaFX 21, SceneBuilder (FXML + CSS), TCP Socket-ak (`ServerSocket` / `Socket`), Hari Anitzak (`ExecutorService`, `Thread`), Gson (NDJSON), MySQL (`jatetxea_db`), jBCrypt, Ikonli (FontAwesome 5)

---

## 1. Helburua eta Ezaugarri Nagusiak

`TxatAplikazioa` 1T Jatetxeko aplikazio guztietan (TPV, KDS, BDS, Biltegia, Admin, Android/Tablet) barneratzeko edo modu independentean erabiltzeko sortutako **denbora errealeko txat-sistema** da.

Ez du HTTP/REST APIrik erabiltzen mezularitzarako: komunikazio guztia **TCP Socket zuzenen** eta **hari anitzen (multithreading)** bidez egiten da, **Ubuntu** zerbitzari dedikatu batean entzuten (`TCP :5555`).

### Bi Funtzionamendu Modu
1. **1T Jatetxea Barne Txata (`JATETXEA_1T`):**
   - Langile bakoitzak bere aplikazioko **erabiltzaile eta pasahitz / 4 digituko PIN berarekin** egiten du saio-hasiera (`jatetxea_db.langileak` taularen aurka BCrypt bidez, eta MySQL erabilgarri ez badago, 15 langile ofizialen memorian gordetako *fallback* moduarekin).
   - **Talde Orokorra (`OROKORRA`)** + **4 sail-kanal** (`ADMIN_KUDEATZAILEAK`, `ZERBITZARIAK`, `SUKALDARIAK`, `BILTEGIKOAK`) rolaren araberako sarbide-kontrolarekin.
   - **1-1 Elkarrizketa Pribatuak (`DM:<id1>:<id2>`)** edozein lankideren artean.
   - Sukalde eta jantokirako **mezu azkarren txantiloiak** (*"Platera prest dago!"*, *"Premiazkoa mahaian"*, *"Ogia falta da"*, *"Stock baxua biltegian"*).
2. **Txat Irekia (`OPEN` — WhatsApp estilokoa):**
   - Sare lokaleko edozein erabiltzailek **telefono zenbakia** eta **erakusteko izena** sartuta erabil dezake.
   - **# Sareko Gela Irekia (`PUBLIKOA`)** eta **1-1 txat pribatuak** telefono zenbakiz (`+ Txat berria (Telefono zenbakia)`).
   - Linean (`Online`) adierazleak, irakurri gabeko mezuen kontagailuak (*badges*), *"Idazten ari da..."* abisuak eta irakurketa-berrespenak (`✓` / `✓✓`).

---

## 2. Arkitektura Teknikoa (Hariak eta Socket-ak)

```text
+-----------------------------------+        TCP / NDJSON (:5555)        +-------------------------------------+
| Bezeroak (JavaFX / TPV / Tablet)  | <================================> | TxatZerbitzaria (Ubuntu :5555)      |
| - TxatBezeroa (Socket)            |                                    | - ServerSocket.accept() haria       |
| - TxatClient-Listener (Daemon)    |                                    | - ExecutorService (Thread Pool)     |
| - TxatClient-Sender (Async)       |                                    | - ClientHandler (bezero bakoitzeko) |
| - Platform.runLater() -> JavaFX   |                                    | - RoomManager (ConcurrentHashMap)   |
+-----------------------------------+                                    | - AuthService + HistoryService      |
                                                                         +-------------------------------------+
```

### 2.1. Zerbitzariaren Hari-Egitura (`server/`)
- **[TxatZerbitzaria.java](file:///c:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/txat_java_app/TxatAplikazioa/src/main/java/java_fx/txataplikazioa/server/TxatZerbitzaria.java):**
  `ServerSocket` irekitzen du (`0.0.0.0:5555`) eta `TxatServer-Accept` izeneko hari dedikatu batean bezeroen konexioak onartzen ditu. Bezero berri bakoitzeko `ClientHandler` bat bidaltzen du `ExecutorService` (`CachedThreadPool`) hari-multzora.
- **[ClientHandler.java](file:///c:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/txat_java_app/TxatAplikazioa/src/main/java/java_fx/txataplikazioa/server/ClientHandler.java):**
  Bezero bakoitzeko hari propioa (`Runnable`). `BufferedReader.readLine()` bidez NDJSON paketeak irakurtzen ditu eta `synchronized (writeLock)` bidez idazketak babesten ditu hari desberdinetako mezuak ez nahasteko.
- **[RoomManager.java](file:///c:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/txat_java_app/TxatAplikazioa/src/main/java/java_fx/txataplikazioa/server/RoomManager.java):**
  `ConcurrentHashMap` bidez kudeatzen ditu saio aktiboak (`AppMode -> (userId -> ClientHandler)`), talde-baimenak, mezu pribatuen bideratzea, *typing* abisuak eta erabiltzaile-zerrenden hedapena (`broadcastUserList`).
- **[TxatZerbitzariaMain.java](file:///c:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/txat_java_app/TxatAplikazioa/src/main/java/java_fx/txataplikazioa/server/TxatZerbitzariaMain.java):**
  Ubuntu zerbitzarian terminalean edo `systemd` zerbitzu gisa exekutatzeko sarrera-puntua (`txat-zerbitzaria.jar`).

### 2.2. Bezeroaren Hari-Egitura (`client/`)
- **[TxatBezeroa.java](file:///c:/Dev/GoierriEskola/1T_Jatetxea_erronka_agents/01_aplikazioak/txat_java_app/TxatAplikazioa/src/main/java/java_fx/txataplikazioa/client/TxatBezeroa.java):**
  - `TxatClient-Listener` (Daemon haria): zerbitzaritik datozen JSON lerroak etengabe entzuten ditu.
  - `TxatClient-Sender`: bidalketa guztiak atzeko planoko hari-ilaran egiten ditu, JavaFX UI haria inoiz blokeatu gabe.
  - Kontroladoreak (`ChatMainController`, `Login1TController`, `LoginOpenController`) beti `Platform.runLater(...)` erabiliz eguneratzen dute interfazea.

---

## 3. Komunikazio Protokoloa (NDJSON over TCP)

Mezu bakoitza UTF-8 lerro bakarreko JSON objektu bat da (`\n` amaierarekin). Horri esker, Java bezeroez gain, C# TPV-a, Android PDA/TV edo Flutter aplikazioak ere zuzenean konekta daitezke TCP socket bidez.

### Pakete Motak (`PacketType`)
| Mota | Norabidea | Funtzioa |
| :--- | :--- | :--- |
| `AUTH_1T` | Bezeroa → Zerbitzaria | 1T langilearen autentifikazioa (`username`, `password` / PIN). |
| `AUTH_OPEN` | Bezeroa → Zerbitzaria | Bertsio Irekiko sarrera (`phone`, `displayName`, `avatarColor`). |
| `AUTH_OK` / `AUTH_ERROR` | Zerbitzaria → Bezeroa | Saio-hasieraren emaitza, erabiltzailea, baimendutako gelak eta direktorioa. |
| `MSG_GROUP` | Bi norabideak | Talde/sail baterako mezua (`targetId` = gela-kodea). |
| `MSG_PRIVATE` | Bi norabideak | 1-1 mezu pribatua (`targetId` = hartzailearen IDa / telefonoa). |
| `USER_LIST` | Zerbitzaria → Bezeroa | Konektatutako eta erregistratutako erabiltzaileen zerrenda eguneratua. |
| `HISTORY_REQ` / `HISTORY_RES` | Bi norabideak | Elkarrizketa baten aurreko mezu-historiala eskatu eta jasotzea. |
| `TYPING` | Bi norabideak | Erabiltzaile bat idazten ari dela adieraztea. |
| `READ_RECEIPT` | Bi norabideak | Mezua irakurri dela berrestea (`✓✓`). |
| `SYSTEM_NOTICE` | Zerbitzaria → Bezeroa | Sarrera/irteera edo sistemako oharra. |
| `PING` / `PONG` / `DISCONNECT` | Bi norabideak | Konexioa egiaztatzea eta saioa txukun ixtea. |

### JSON Pakete Adibidea
```json
{"type":"MSG_GROUP","mode":"JATETXEA_1T","messageId":"msg-9f8a7b6c","roomId":"SUKALDARIAK","senderId":"ainhoa_chef","senderName":"Ainhoa Goikoetxea","senderRole":"Sukaldaria","targetId":"SUKALDARIAK","content":"3. mahaiko txuleta prest dago!","timestamp":"2026-12-03T09:15:30"}
```

---

## 4. Diseinu Sistema (1T Jatetxea) eta SceneBuilder FXML/CSS Egitura

Interfazeak **1T Jatetxea (Italiar-Euskaldun Diseinu Sistema)** jarraitzen du:
- **Kolore nagusiak:** Chianti Ardo Gorria (`#881337`), Pomodoro Rustico (`#9f1239`), Irina Txuria (`#f8fafc`), Marmol Zuria (`#ffffff`), Baso Berdea (`#15803d`), Toskana Terrakota (`#c2410c`), Mediterraneo Urdina (`#0284c7`).
- **Gai duala:** Gai Argia (lehenetsia) eta Gai Iluna (`Gai Iluna` / `Gai Argia` botoiarekin aldatzen da denbora errealean).

### FXML Fitxategiak (SceneBuilder-ekin irekigarriak)
- `src/main/resources/java_fx/txataplikazioa/fxml/mode-select-view.fxml` — Hasierako pantaila (1T vs Irekia + IP/Portua + Zerbitzari lokala).
- `src/main/resources/java_fx/txataplikazioa/fxml/login-1t-view.fxml` — 1T langileen saio-hasiera (erabiltzailea + pasahitza/PIN + demo aukeraketa).
- `src/main/resources/java_fx/txataplikazioa/fxml/login-open-view.fxml` — Telefono zenbaki bidezko saio-hasiera.
- `src/main/resources/java_fx/txataplikazioa/fxml/chat-main-view.fxml` — Txat leiho nagusia.
- `src/main/resources/java_fx/txataplikazioa/fxml/components/chat-list-item.fxml` — Ezkerreko zerrendako txartela.
- `src/main/resources/java_fx/txataplikazioa/fxml/components/message-bubble.fxml` — Mezu-burbuila.

### CSS Fitxategiak
- `css/base.css` — Tipografia (`Segoe UI` / `Inter`) eta scrollbar modernoak.
- `css/theme-light.css` — 1T Jatetxea gai argia.
- `css/theme-dark.css` — 1T Jatetxea gai iluna.
- `css/chat-components.css` — Goiburua, txartelak, botoiak, avatar zirkularrak, egoera-txapak eta burbuilak.

---

## 5. Beste Aplikazioetan Barneratzea (`TxatEmbed` eta CLI)

1T Jatetxeko beste JavaFX aplikazioek (Admin, Sukaldea KDS, Barra BDS, Biltegia) erabiltzailearen saio berarekin ireki dezakete txata:

### Java Kode Bidez (`TxatEmbed`)
```java
TxatEmbed.openChatWindow("192.168.20.10", 5555, "ainhoa_chef", "3001");
```

### Komando-lerroko Parametroekin
```powershell
.\mvnw.cmd javafx:run "-Djavafx.args=--host=192.168.20.10 --port=5555 --user=mikel_zerb --pass=1001"
```

---

## 6. Ubuntu Zerbitzarietan Hedapena (`systemd`)

Zerbitzaria bi Ubuntu makinatan zabaldu da `txat-zerbitzaria.service` gisa (`TCP :5555`):

| Makina | IP / Portua | `TXAT_DB_URL` | Egoera |
| :--- | :--- | :--- | :--- |
| **Ubuntu Makina Fisikoa (`1taldea-dmz`)** | `192.168.20.10:5555` | `192.168.10.19:3306/jatetxea_db` | `active (running)` |
| **Ubuntu Makina Birtuala (`Erronka-Ubuntu`)** | `127.0.0.1:5555` (VBox NAT) | `192.168.10.5:3306/jatetxea_db` | `active (running)` |

### Paketea sortu eta zerbitzarian exekutatzeko
```powershell
cd 01_aplikazioak\txat_java_app\TxatAplikazioa
.\mvnw.cmd clean test package
# Sortutako JARa: target/txat-zerbitzaria.jar
```
```bash
java -jar /opt/txat-zerbitzaria/txat-zerbitzaria.jar 5555 0.0.0.0
```

---

## 7. Probak eta Egiaztapena

- **Unitate eta Socket Integrazio Probak:** `src/test/java/java_fx/txataplikazioa/TxatSocketIntegrationTest.java`
  - `test1TGroupAndPrivateMessaging`: bi bezero (`ainhoa_chef` eta `mikel_zerb`) TCP bidez konektatu, sail-baimenak egiaztatu, `OROKORRA` talde-mezua bidali eta 1-1 mezu pribatua trukatu (`2/2` gaindituta).
  - `testOpenModePhoneToPhoneChat`: bi bezero telefono zenbakiz konektatu eta 1-1 mezu pribatua trukatu.
- **Ubuntu Zerbitzari Proba Errealak:** `192.168.20.10:5555` eta `127.0.0.1:5555` portuetara `AUTH_1T` paketeak bidalita `AUTH_OK` erantzuna jasota.
