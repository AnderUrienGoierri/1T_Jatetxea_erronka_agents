# Erronka 1 - Jatetxea Sare Sistema eta Aplikazioen Hedapena
## 02. OPNsense Suebakia eta Segurtasun Matrizea

---

### Eramangarriko VM ingurunearen salbuespena

Dokumentu honen gainerako atalak jatorrizko diseinua dira, ez gelan ezarritako konfigurazioaren egiaztapena. Eramangarriko VM ingurunean erabiltzaileak Windows Serverreko datu-basea erabiltzea hautatu du; horregatik, DMZtik LANera debeku osoaren ordez salbuespen hauek aplikatu dira:

| Jatorria | Helburua | Protokoloa eta portua | Ekintza |
| :--- | :--- | :--- | :--- |
| Ubuntu `192.168.20.10` | Windows Server `192.168.10.10` | TCP `3306` | MySQL baimendu |
| Ubuntu `192.168.20.10` | Windows Server `192.168.10.10` | TCP/UDP `53` | DNS baimendu |
| DMZ sarea | LAN sarea | Gainerako trafikoa | Blokeatu |

VM lokalean LANetik Ubunturako TCP `22`, `80`, `443`, `5000` eta `5050` baimentzen dira. WANetik DMZra `80` eta `5050` argitaratzeko arauak daude; APIa OPNsense WAN bidez ostalaritik probatu da, erantzun-bidea zuzentzeko source NAT arau mugatua gehitu ondoren. `192.168.1.130:5050` VirtualBox forwarda Ubuntutik OPNsense-ra mugitu da, baina kanpoko Wi-Fi bezeroaren proba falta da. Kudeaketarako VirtualBox NAT ostalaritik OPNsense-ra SSH eta WebGUI baimentzen dira; hau ez dator bat beheko LAN hutseko kudeaketa-diseinuarekin. Ubuntura localhostetik zuzenean sartzeko forwardak mantentzen dira, eta OPNsense saihesten dute. Egoera, probak eta oraindik ebazteko dauden puntuak [checklistaren txostenean](../../../05_erronka_egin_beharrak/sistema_informatikoak_zibersegurtasuna/Checklist_zibersegurtasuna_VM_lokala_azterketa.md) daude.

#### Langileen VLANetarako VM lokaleko politika

VLANak eta helbideak [sare-topologian](./01_sare_topologia_eta_azpiegitura.md) daude. VLAN bakoitzean sarrerako arauak ordena honetan aplikatzen dira:

1. DHCP eskaerak baimendu eta OPNsense relay bidez `192.168.10.10` Windows DHCPra bidali.
2. Windows Server horretara DNS eta Active Directory atakak baimendu: TCP/UDP `53`, `88`, `389`, `464`; TCP `135`, `445`, `636`, `3268`, `3269`, `49152:65535`; UDP `123`.
3. Ubuntu DMZra TCP `80`, `443`, `5000` eta `5050` baimendu.
4. Administrazio VLANari soilik gehitu Ubuntu SSH (`22`), Windows SSH/RDP (`22`, `3389`) eta bere OPNsense atebideko SSH/WebGUI (`22`, `8443`).
5. Gainerako sare pribatuetarako IPv4 trafikoa blokeatu eta gainerako IPv4 Interneteko trafikoa baimendu. VLANetako IPv6 trafiko orokorra blokeatzen da.

Proba-bezeroekin lau VLANetako DHCP, DNS, AD zerbitzu-portu nagusiak, API eta Internet egiaztatu dira; VLANen arteko konexio saiakerak ez dira ireki. Hau ez da benetako domeinu-elkartze baten edo GPO aplikazioaren proba. Gainera, trunk partekatuan VM batek etiketak faltsutu ditzake; suebaki-probek ez dute switch kudeatu bateko access-portu isolamendua ordezkatzen.

---

### 1. Sarrera eta Segurtasun Printzipioak

OPNsense suebakiak azpiegitura osoaren segurtasun-nukleo gisa jokatzen du. Bere zeregina da sare-eremu ezberdinen (WAN, LAN eta DMZ) arteko komunikazioak ikuskatzea, baimendutako zerbitzuak soilik igarotzen uztea eta gainerako trafiko guztia lehenespenez ukatzea (**Default Deny** printzipioa).

**Portuen testuingurua:** matrize honetako `5000` urruneko Ubuntu/DMZ hedapeneko API portua da. Tokiko Docker garapenean Admin IT Zentrala `localhost:5000` da, eta APIa `localhost:5050` da (`5050:5000` mapaketa).

Zibersegurtasuneko printzipio nagusi hauek aplikatzen dira:
1. **Gutxieneko Pribilegioen Printzipioa (Least Privilege):** Behar-beharrezkoak diren atakak eta protokoloak soilik irekitzen dira.
2. **DMZ Gunearen Isolamendu Erabatekoa:** DMZko zerbitzariek ez dute inoiz baimenik barneko LAN sarera konexiorik hasteko. DMZko zerbitzari bat konprometitua suertatuko balitz ere, erasotzaileak ezin du barne-sarera jauzi egin.
3. **Helbide Bideraketa Segurua (NAT):** Barneko IP pribatuak ez dira kanpoan erakusten; Port Forwarding (DNAT) bidez kanpotik eskuragarri egon behar duten zerbitzu bakarrak (Web/API) bideratzen dira.

---

### 2. OPNsense Interfazeak eta Subinterfazeak

| Interfazearen Izena | Fisikoa / Mota | IP Helbidea / Maskara | Deskribapena |
| :--- | :--- | :--- | :--- |
| **WAN** | `em0` (edo `vtnet0`) | DHCP / NAT IP | Interneteko konexioa |
| **LAN** | `em1` (edo `vlan10`) | `192.168.10.1 / 24` | Barne enpresa-sarea (Active Directory eta bezeroak) |
| **DMZ** (OPT1) | `em2` (edo `vlan20`) | `192.168.20.1 / 24` | Desmilitarizatutako gunea (Ubuntu Web, API eta DB) |

---

### 3. Segurtasun Matrizea (Firewall Trafiko-Fluxuak)

Ondorengo taulak definitzen du guneen arteko trafiko-baimenen eta debekuen matrize zorrotza:

| Jatorria | Helburua | Protokoloa | Helburuko Portua | Ekintza | Arrazoia eta Azalpena |
| :--- | :--- | :---: | :---: | :---: | :--- |
| **LAN** | **DMZ** | TCP | `80`, `443` | **PASS** | Langileen gailuek web aplikazioa kargatzeko |
| **LAN** | **DMZ** | TCP | `5000`, `5001` | **PASS** | TPV, KDS eta PDA bezeroek REST APIarekin hitz egiteko |
| **LAN** | **DMZ** | TCP | `22` | **PASS** | LANeko administratzaileak Ubuntu kudeatzeko (SSH) |
| **LAN** | **DMZ** | Edozein | Edozein | **BLOCK** | Gainerako ataka guztiak blokeatuta |
| **LAN** | **WAN** | Edozein | Edozein | **PASS** | LANeko ekipoek internetera irteteko baimena (NAT bidez) |
| **DMZ** | **LAN** | Edozein | Edozein | **BLOCK** | **KRITIKOA:** DMZtik LANera konexioak hasteko debeku osoa |
| **DMZ** | **WAN** | TCP/UDP | `53` | **PASS** | Ubuntuk DNS kontsultak egiteko |
| **DMZ** | **WAN** | TCP | `80`, `443` | **PASS** | Ubuntuk segurtasun paketeak eta eguneraketak jaisteko |
| **DMZ** | **WAN** | Edozein | Edozein | **BLOCK** | Gainerako kanpoko trafiko guztia blokeatuta |
| **WAN** | **DMZ** | TCP | `80`, `443` | **PASS (NAT)** | Kanpoko bezeroak jatetxearen webgunera sartzeko |
| **WAN** | **DMZ** | TCP | `5000` | **PASS (NAT)** | Bezeroen Flutter mugikorrak APIra sartzeko (edo reverse proxy bidez) |
| **WAN** | **DMZ** | Edozein | Edozein | **BLOCK** | DMZko SSH (22) eta MySQL (3306) kanpotik guztiz ezkutuan |
| **WAN** | **LAN** | Edozein | Edozein | **BLOCK** | WANetik barneko LANera sartzeko debeku absolutua |

```mermaid
flowchart TD
    WAN["WAN (Internet / Kanpoko Bezeroak)"]
    LAN["LAN (Windows Server & Langileak)"]
    DMZ["DMZ (Ubuntu Server: Web, API, DB)"]

    WAN -->|"Port 80, 443, 5000 (DNAT)"| DMZ
    WAN -.->|"ERABAT BLOKEATUTA"| LAN

    LAN -->|"Port 80, 443, 5000 (API/Web)<br/>Port 22 (Admin SSH)"| DMZ
    LAN -->|"Interneterako Sarbidea (NAT)"| WAN

    DMZ -.->|"ERABAT BLOKEATUTA (Drop)"| LAN
    DMZ -->|"Port 80, 443 (Apt Update)<br/>Port 53 (DNS)"| WAN
```

---

### 4. NAT Konfigurazioa (Network Address Translation)

#### 4.1. Port Forwarding (Destination NAT / Inbound)
Kanpoko bezeroek Internetetik jatetxeko webgunera eta APIra sartu ahal izateko, OPNsense-n honako bideraketak ezartzen dira (`Firewall` -> `NAT` -> `Port Forward`):

| Araua | Interfazea | Protokoloa | Jatorria | Helburua (WAN IP) | Bideratu hona (Redirect Target) | Bideratze Portua |
| :--- | :---: | :---: | :---: | :---: | :--- | :---: |
| **Web HTTP** | WAN | TCP | Edozein | WAN Address : 80 | `192.168.20.10` | 80 |
| **Web HTTPS** | WAN | TCP | Edozein | WAN Address : 443 | `192.168.20.10` | 443 |
| **API REST** | WAN | TCP | Edozein | WAN Address : 5000 | `192.168.20.10` | 5000 |

> **Zibersegurtasun Oharra:** MySQL datu-basearen ataka (`3306`) eta SSH ataka (`22`) ez dira inoiz WAN interfazean bideratuko. Horrela bermatzen da datu-basea kanpoko brute-force eta SQL injekzio zuzenetatik erabat isolatuta egotea.

#### 4.2. Outbound NAT (Irteerako Trafikoa)
* **Modua:** *Hybrid Outbound NAT Rule Generation*.
* LAN (`192.168.10.0/24`) eta DMZ (`192.168.20.0/24`) sareetatik irteten diren paketeek OPNsense-ren WAN IP helbidea hartzen dute automatikoki (Masquerading).

---

### 5. OPNsense Gogortzea eta Segurtasun Ezarpen Gehigarriak

1. **Bogon eta Private Networks Blokeoa:**
   - WAN interfazean gaituta: `Block private networks` (RFC 1918) eta `Block bogon networks` (trafiko faltsua ekiditeko).
2. **Anti-Spoofing Babesa:**
   - OPNsense-k automatikoki egiaztatzen du interfaze bakoitzetik sartzen diren paketeen jatorrizko IPa dagokion azpisarekoa dela.
3. **SSH eta WebGUI Kudeaketa Segurua:**
   - WebGUI eta SSH administrazioa LAN interfazetik soilik baimenduta dago (`192.168.10.0/24`), inoiz ez DMZtik edo WANetik.
4. **Intrusion Detection System (IDS/IPS):**
   - Suricata motorra gaitzea gomendatzen da DMZ interfazean, HTTP eta API eskaeren artean web-erasoak (SQLi, XSS, Path Traversal) detektatzeko eta blokeatzeko.
