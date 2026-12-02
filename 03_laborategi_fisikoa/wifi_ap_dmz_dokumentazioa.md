# Wi-Fi Sarbide Puntuaren (AP) Konfigurazioa DMZ Sarean (`192.168.20.0/24`)

Dokumentu honek **1T Jatetxea Erronkako** laborategi fisikoan mahai gaineko switch-eko **DMZ (`VLAN 20`, `192.168.20.0/24`)** atakan konektatutako **Cisco Linksys WRT160N V2** Wi-Fi sarbide puntuaren (AP) diagnostikoa, konfigurazioa, Ubuntu DMZ zerbitzarian egindako egokitzapenak (Odoo portua) eta egiaztapen probak jasotzen ditu.

Helburua: portatilak, mugikorrak eta tabletak **kable gabe (Wi-Fi bidez)** konektatu ahal izatea eta zuzenean atzitzea DMZ-ko zerbitzuetara (**Web publikoa**, **REST APIa**, **Odoo ERP**) eta Internetera, barneko LAN sarearen (`192.168.10.0/24`) Zero-Trust isolamendua mantenduz.

---

## 1. Hardwarearen Identifikazioa

| Parametroa | Balioa |
| :--- | :--- |
| **Gailua / Eredua** | Cisco Linksys **WRT160N V2** (*Wireless-N Broadband Router*) |
| **Laborategiko Etiketa** | `LINKSYS 1` |
| **Serie Zenbakia (`S/N`)** | `CSE11HC65221` |
| **LAN MAC Helbidea** | `00:23:69:26:C7:E2` |
| **Wi-Fi BSSID (2.4 GHz)** | `00:23:69:26:C7:E4` |
| **Firmware Bertsioa** | `v2.0.01` |
| **WPS PIN (etiketa)** | `33039145` |
| **Elikadura** | `12V == 1A` |
| **Kableatu Fisikoa** | **LAN 1 ataka** (ez `Internet/WAN`) ↔ Mahai gaineko **Cisco SG200-50** switch-eko **DMZ** blokea (`GE7–GE12` / `GE31–GE36`, `VLAN 20`, `20UP`) |

| Aurrealdea (LED egoera: Power + Wi-Fi + LAN 1) | Azpiko Etiketa (Eredua, MAC, Serie zk.) |
| :---: | :---: |
| ![Linksys WRT160N V2 aurrealdea](irudiak/ap_linksys_wrt160n_aurrealdea.jpg) | ![Linksys WRT160N V2 etiketa](irudiak/ap_linksys_wrt160n_etiketa.jpg) |

---

## 2. Hasierako Diagnostikoa eta Aurkitutako Arazoak (2026-12-02)

DMZ sarean (`enp1s0`, `VLAN 20`) egindako Layer-2 ARP/DHCP azterketan eta Ubuntu DMZ zerbitzariaren (`192.168.20.10`) ikuskapenean **hiru arazo kritiko** detektatu ziren:

1. **AP-aren IP okerra (`192.168.10.2`):** Linksys WRT160N V2 gailuak aurreko konfigurazio batetik `192.168.10.2/24` LAN IP estatikoa zeukan, DMZ (`192.168.20.0/24`) sarearen kanpokoa.
2. **Rogue DHCP Zerbitzaria aktibo VLAN 20-an:** Linksys gailuaren barneko DHCP zerbitzaria (`lan_proto=dhcp`) gaituta zegoen eta `192.168.10.1–192.168.10.50` helbideak eskaintzen zituen DMZ sarean, OPNsense-eko DMZ DHCP zerbitzariarekin (`192.168.20.1`) gatazka sortuz. Horregatik, Wi-Fi bezeroek IP okerrak jaso zitzaketen eta ezin zuten `192.168.20.x` zerbitzuetara edo Internetera irten.
3. **Odoo ERP (`8070`) localhost-era mugatuta (`127.0.0.1`):** Ubuntu DMZ zerbitzarian (`192.168.20.10`), `/home/taldea1/odoo-erp/docker-compose.yml` fitxategian `odoo` edukiontzia `127.0.0.1:8070:8069` helbidean soilik argitaratuta zegoen (Tailscale Serve `100.123.223.123:8070` helbidean entzuten zegoelako). Ondorioz, DMZ/Wi-Fi zein LAN sareko bezeroek ezin zuten `http://192.168.20.10:8070` atzitu.

---

## 3. Aplikatutako Konfigurazioa

### 3.1. Cisco Linksys WRT160N V2 — Access Point (Layer-2 Bridge) Modua

Router domestiko bat **Access Point puru** bihurtzeko (bikoitzeko NATik eta DHCP gatazkarik gabe), Ethernet kablea **LAN 1** atakan mantendu da (`WAN/Internet` ataka hutsik) eta WebGUI bidez (`apply.cgi`) honako parametroak ezarri dira:

| Atala | Parametroa | Balio Konfiguratua |
| :--- | :--- | :--- |
| **Basic Setup (LAN)** | Host Name (`wan_hostname`) | `Taldea1-AP` |
| **Basic Setup (LAN)** | Kudeaketa IPa (`lan_ipaddr`) | **`192.168.20.2`** |
| **Basic Setup (LAN)** | Azpisare Maskara (`lan_netmask`) | `255.255.255.0` |
| **Basic Setup (DHCP)** | DHCP Server (`lan_proto`) | **Disabled (`static`)** — OPNsense (`192.168.20.1`) da DMZ-ko DHCP bakarra |
| **Basic Setup (Time)** | Ordu-zona (`time_zone`) | `UTC+01:00` (`+01 2 2`, DST aktibo) |
| **Wireless Basic** | Network Mode (`wl_net_mode`) | `Mixed` (2.4 GHz, 802.11b/g/n, 20 MHz) |
| **Wireless Basic** | **SSID (`wl_ssid`)** | **`Taldea1`** |
| **Wireless Basic** | SSID Broadcast (`wl_closed`) | **Enabled (`0`)** |
| **Wireless Security** | Segurtasun Modua (`security_mode2`) | **`WPA2 Personal`** |
| **Wireless Security** | Zifratzea (`wl_crypto`) | **`AES (CCMP)`** |
| **Wireless Security** | **Wi-Fi Pasahitza (`wl_wpa_psk`)** | **`1Taldea1`** |
| **Administrazioa** | WebGUI Helbidea | `http://192.168.20.2` *(DMZ / Wi-Fi saretik kudeagarri)* |
| **Administrazioa** | WebGUI Kredentzialak | `admin` / `admin` |

> **Ohar teknikoa:** AP moduan (`lan_proto=static`, `WAN` deskonektatuta), Linksys-ak ez du gateway lehenetsirik behar trafikoa pasatzeko; Layer-2 switch/bridge gisa jokatzen du. Horregatik, WebGUI kudeaketa (`http://192.168.20.2`) **DMZ/Wi-Fi saretik (`192.168.20.0/24`)** atzitzen da (adibidez `Taldea1` Wi-Fi-tik edo `192.168.20.10` zerbitzaritik).

### 3.2. Ubuntu DMZ (`192.168.20.10`) — Odoo `8070` Ataka Sarean Irekitzea

`tailscaled` (`100.123.223.123:8070`) zerbitzuarekin ataka-gatazkarik sortu gabe (`0.0.0.0:8070` -> `address already in use`), `/home/taldea1/odoo-erp/docker-compose.yml` fitxategian `odoo` zerbitzuaren portuak bi IP zehatzetara lotu dira:

```yaml
    ports:
      - "127.0.0.1:8070:8069"
      - "192.168.20.10:8070:8069"
```

Ondoren `docker compose up -d` exekutatu da, Tailscale Serve zein sare lokaleko (`192.168.20.10:8070`) sarbidea aldi berean aktibo mantenduz.

---

## 4. Sare Topologia (Wi-Fi DMZ Integrazioa)

```mermaid
flowchart LR
    subgraph WIFI["Wi-Fi Bezeroak (SSID: Taldea1 · WPA2-AES)"]
        direction TB
        MOB["Mugikorrak / Tabletak\n(Flutter App / Android PDA)\nDHCP: 192.168.20.x"]
        PORT["Portatilak (Kable Gabe)\nDHCP: 192.168.20.x"]
    end

    AP["Linksys WRT160N V2 (LINKSYS 1)\nAP / Bridge Modua · DHCP: OFF\nIP: 192.168.20.2/24\nLAN 1 Portua"]
    SW["Cisco SG200-50 (Mahaia)\nDMZ Blokea (VLAN 20 · 20UP)"]
    OPN["OPNsense OPT1/DMZ\n192.168.20.1/24\nDHCP + Gateway + Firewall"]
    UBU["Ubuntu DMZ (1taldea-dmz)\n192.168.20.10/24\n• Web :80\n• REST API :5050\n• Odoo ERP :8070"]
    INET["Internet\n(WAN VLAN 30)"]
    LAN["Barne LAN (VLAN 10)\n192.168.10.0/24\n(WinServer AD/MySQL)"]

    MOB -. "2.4 GHz Wi-Fi" .-> AP
    PORT -. "2.4 GHz Wi-Fi" .-> AP
    AP <-- "LAN 1 ↔ DMZ Port" --> SW
    SW <-- "VLAN 20" --> OPN
    SW <-- "VLAN 20" --> UBU
    OPN -- "Pass: OPT1 -> any" --> INET
    OPN -. "Block: DMZ -> LAN\n(Zero-Trust)" .-x LAN
```

---

## 5. Wi-Fi Bezeroentzako Sarbide Gida (Portatilak, Mugikorrak eta Tabletak)

1. Konektatu gailua **`Taldea1`** Wi-Fi sarera (pasahitza: **`1Taldea1`**, segurtasuna: `WPA2-Personal / AES`).
2. Gailuak automatikoki jasoko du IPa OPNsense-en DHCP zerbitzaritik:
   - **IP helbidea:** `192.168.20.x / 255.255.255.0`
   - **Gateway / DNS:** `192.168.20.1`
3. Erabili ondoko helbideak aplikazio eta nabigatzaileetan:

| Zerbitzua | Helbidea (URL) | Protokoloa / Ataka | Oharrak |
| :--- | :--- | :--- | :--- |
| **Web Publikoa (PHP/Apache)** | `http://192.168.20.10` | HTTP (`TCP 80`) | Bezeroen webgunea eta karta |
| **REST API Nagusia (.NET)** | `http://192.168.20.10:5050/api/v1` | HTTP (`TCP 5050`) | Mugikorreko (Flutter / Android) eta TPV API base URL-a |
| **REST API Swagger / Health** | `http://192.168.20.10:5050/swagger`<br>`http://192.168.20.10:5050/health` | HTTP (`TCP 5050`) | API dokumentazioa eta egoera-egiaztapena |
| **Odoo 17 ERP** | `http://192.168.20.10:8070` | HTTP (`TCP 8070`) | ERP eta HR ataria (`admin` / `admin`) |
| **OPNsense WebGUI** | `https://192.168.20.1` | HTTPS (`TCP 443`) | Suebaki kudeaketa (`root` / `opnsense`) |
| **Linksys AP WebGUI** | `http://192.168.20.2` | HTTP (`TCP 80`) | AP kudeaketa DMZ/Wi-Fi saretik (`admin` / `admin`) |

---

## 6. Egiaztapen Probak (2026-12-02)

| Proba | Metodoa / Helbidea | Emaitza |
| :--- | :--- | :--- |
| **AP Kudeaketa IPa** | `http://192.168.20.2/index.asp` (`192.168.20.10`-tik) | `HTTP 200`, `lan_ipaddr=192.168.20.2`, `lan_proto=static` (DHCP OFF) |
| **Rogue DHCP Ezabatzea** | Raw `DHCPDISCOVER` proba `enp1s0` (VLAN 20) interfazean | Eskaintza bakarra: OPNsense (`192.168.20.1`, `bc:ee:7b:77:22:ec` → `192.168.20.29`). Linksys-ak (`00:23:69:26:c7:e2`) ez du jada DHCP eskaintzarik bidaltzen |
| **Wi-Fi Seinalea eta Segurtasuna** | `netsh wlan show networks mode=bssid` (`ANDER-SGB5PRO`) | `SSID: Taldea1`, `BSSID: 00:23:69:26:c7:e4`, `WPA2-Personal / CCMP (AES)`, **Seinalea: % 99** (`2.4 GHz`) |
| **Web Publikoa** | `http://192.168.20.10/` | **`HTTP 200`** (`128,446 bytes`) |
| **REST API** | `http://192.168.20.10:5050/health` | **`HTTP 200`** (`208 bytes`, Healthy) |
| **Odoo 17 ERP** | `http://192.168.20.10:8070/web/login` | **`HTTP 200`** (`19,613 bytes`) |
| **Zero-Trust Isolamendua** | OPNsense `OPT1` araua (`Block OPT1 net -> LAN net`) | DMZ/Wi-Fi bezeroek ezin dute `192.168.10.0/24` barne sarea (AD/MySQL) zuzenean atzitu |
