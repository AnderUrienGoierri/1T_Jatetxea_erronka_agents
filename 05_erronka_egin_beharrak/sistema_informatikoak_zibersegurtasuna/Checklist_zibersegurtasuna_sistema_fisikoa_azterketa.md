# Erronka 1 — sistema fisikoaren zibersegurtasun-checklista

## Azterketa-esparrua

- **Data:** 2026-11-30.
- **Helburua:** `CheckList_zibersegurtasuna_Erronka1.pdf` dokumentuko **1. SARE-AZPIEGITURA ETA HEDAPENA 2104 GELAN** mugarria egiaztatzea.
- **Ingurunea:** 2104 gela; eramangarria mahai gaineko switcharen LAN atakara Ethernet bidez konektatuta egon behar da.
- **Aztertutako frogak:** erabiltzaileak emandako Windows `ipconfig` eta Ubuntu `ip -br a` / `ifconfig enp1s0` pantaila-argazkiak, eta 14:13an eramangarriaren Ethernet interfazetik egindako konexio-proba mugatuak.
- **Muga:** ez da switcharen, OPNsense PCaren edo zerbitzarien konfiguraziorik irakurri, eta ez da sareko gailurik eskaneatu. ICMP erantzunik ezak edo TCP timeout batek ez du berez frogatzen gailua itzalita dagoenik; suebakiak trafikoa bazter dezake.

## Espero den topologia

Erabiltzaileak emandako gelako sare-diagramaren eta azalpenaren arabera:

| Sarea | VLANa | Azpisarea |
|---|---:|---|
| LAN | 10 | `192.168.10.0/24` |
| DMZ | 20 | `192.168.20.0/24` |
| WAN / eskolako sarea | 30 | `192.168.115.0/24` |

Eramangarria mahai gaineko switcharen LAN atakan dagoenez, espero den helbidea `192.168.10.x/24` da. 14:13ko proban erabilitako Ethernet interfazeak, ordea, `192.168.20.27/24` zeukan. Horrek ez du espero den LAN konexioa frogatzen; sarrera-puntuaren/VLANaren eta interfaze edo IP konfigurazioaren arteko desadostasuna ikertu behar da. Kausa ez dago oraindik baieztatuta.

## Egoera-irizpidea

- **Egiaztatua:** checklistaren baldintza osoa konfigurazioan eta funtzionamendu-proban baieztatuta.
- **Partzialki egiaztatua:** baldintzaren zati baterako froga badago, baina ez baldintza osorako.
- **Egiaztatu gabe:** emandako frogak ez du baldintza baieztatzen.

Puntu bat **ez markatu** baldintza osoa probatu arte. Une honetan lehen mugarriko bost puntuetako bat ere ez dago osorik egiaztatuta. Lehenik, eramangarriak LAN VLAN 10ean `192.168.10.x/24` helbidea jasotzen duela baieztatu behar da; bestela, LANetik egingo liratekeen ondorengo probak ez dira baliagarriak izango.

## 1. Sare-azpiegitura eta hedapena — 2104 gela

| Egiaztatu beharreko puntua | Egoera | Orain arteko froga eta falta dena |
|---|---|---|
| ☐ **VLAN bidezko segmentazioa:** langile mota bakoitzak VLAN propioa du. | **Egiaztatu gabe; desadostasuna ikusita** | Eramangarria LAN VLAN 10era konektatuta egon behar da, baina 14:13ko Ethernet konfigurazioak `192.168.20.27/24` erakutsi zuen (DMZ sareko helbide-tartea). Horrek ez du berez VLAN IDa edo desadostasunaren kausa frogatzen. Switcharen portu/VLAN konfigurazioa eta bezeroaren IP konfigurazioa alderatu behar dira. |
| ☐ **Mahai gaineko switchetatik konektibitatea:** switch bakoitzetik zerbitzarietara eta Internetera sarbidea dago. | **Egiaztatu gabe; probak ez dira espero zen LANetik egin** | Ethernetetik `192.168.20.1` helbideak pingari erantzun dio eta DNS kontsultak `example.com` ebatzi du, baina eramangarria ez zegoen espero zen `192.168.10.0/24` LAN helbidean. `192.168.10.10` eta `192.168.20.10` pingek ez dute erantzun, eta `1.1.1.1:443` TCP probak timeout egin du; emaitza horiek ez dute LAN sarbidea egiaztatzen. Switch bakoitza LAN VLAN egokian probatu behar da. |
| ☐ **Hasierako suebakia (OPNsense PC-zerbitzarian):** armairuan muntatuta, LAN eta WAN sareak elkar ikusteko oinarrizko konfigurazioarekin. | **Egiaztatu gabe** | `192.168.20.1` helbideak pingari erantzun dio, baina ez da baieztatu OPNsense denik. Ez dago PC fisikoaren kokapenari, LAN `192.168.10.0/24` eta WAN `192.168.115.0/24` loturei edo bideratzeari buruzko frogarik. |
| ☐ **Windows Server 2025 (2104 gela):** suebakiaren bidez Internet eta mahaiko ekipoetatik Escritorio virtual sarbidea. | **Egiaztatu gabe; LANeko sarbide-proba egin gabe** | Aurreko Windows argazkiak `192.168.10.19/24` duen Windows ekipo baten konfigurazioa erakusten du, baina ez du frogatzen Windows Server 2025 denik. Eramangarriaren `192.168.10.10` ping eta RDP `3389/TCP` probak `192.168.20.27` helbidetik egin ziren; ez dute espero zen LANetik dagoen sarbidea baieztatzen. |
| ☐ **Ubuntu zerbitzaria (2104 gela):** suebakiaren bidez Internet eta mahaiko ekipoetatik SSH sarbidea. | **Partzialki egiaztatua; LANeko sarbide-proba egin gabe** | Argazkian Ubuntu `enp1s0` interfazea `UP` eta `192.168.20.10/24` helbidearekin dago; `ifconfig`-ek zero errore erakusten ditu. Eramangarriaren `192.168.20.10` ping eta SSH `22/TCP` probak `192.168.20.27` helbidetik egin ziren, ez espero zen LAN VLAN 10etik. Beraz, LANetik SSH sarbidea eta Interneteko sarbidea baieztatzeke daude. |

### Jasotako IP datuak

| Gailua / interfazea | Behatutako konfigurazioa | Interpretazioa |
|---|---|---|
| Windows — Ethernet, erabiltzailearen pantaila-argazkia | IPv4 `192.168.10.19`, maskara `255.255.255.0`, atebidea `192.168.10.1` | LAN VLAN 10eko helbidearekin bat dator; ez dago argi pantaila-argazki hau 14:13an probatutako eramangarriaren interfaze bera denik. |
| Eramangarria — `Ethernet 5`, 14:13ko proba | DHCP gaituta; IPv4 `192.168.20.27/24`, atebidea/DNS `192.168.20.1` | Ez dator bat mahai gaineko switcharen LAN atakan espero den `192.168.10.x/24` helbidearekin. DHCP gaituta egoteak ez du zehazten zein DHCP zerbitzarik eman duen alokairua edo zergatik esleitu den helbide hori. |
| Ubuntu — `enp1s0` | IPv4 `192.168.20.10/24`, egoera `UP`, broadcast `192.168.20.255`, MTU 1500 | DMZ VLAN 20aren azpisarearekin bat dator; interfazearen egoera bakarrik ez da sarbide-proba. |

Lehen Windows argazkiko `192.168.10.19/24` helbidea eta geroago eramangarrian ikusitako `192.168.20.27/24` helbidea ez datoz bat. Argazki horiek une edo interfaze desberdinetakoak izan daitezke; ez dira gailu beraren une bereko konfiguraziotzat hartu behar.

### Eramangarritik egindako probak

Probak Ethernet interfazeari lotuta egin dira (`Ethernet 5`, 1 Gbps; iturburu-helbidea `192.168.20.27`). Interfazeak ez zuen espero zen LAN `192.168.10.0/24` helbiderik; ondorioz, proba hauek ez dira LAN VLAN 10eko zerbitzu-sarbidearen baliozkotzat hartu behar.

| Proba | Emaitza | Ondorio mugatua |
|---|---|---|
| Ethernet IP konfigurazioa | `192.168.20.27/24`; atebidea eta DNS `192.168.20.1` | Interfazea aktibo dago, baina helbidea ez dator bat LAN VLAN 10ean espero den `192.168.10.x/24` helbidearekin. |
| Ping `192.168.20.1` | Erantzuna | Helbidea ping bidez iristen da; ez du gailuaren identitatea edo LAN VLANerako sarbidea frogatzen. |
| Ping `192.168.10.1`, `192.168.10.10` eta `192.168.20.10` | Erantzunik ez (`192.168.20.27` iturburutik) | Erantzunik ez dago proba honetan; iturburua ez zegoen espero zen LAN VLAN 10eko helbidean, beraz emaitzek ez dute LANeko sarbidea baieztatzen. |
| DNS `example.com` → `192.168.20.1` | Ebatzi da (`172.66.147.243`) | DNS eskaera eta erantzuna ibili dira une horretan erabilitako sare-konfiguraziotik; ez du LANeko DNS edo Interneteko web sarbidea frogatzen. |
| TCP `192.168.10.10:3389` (RDP) | Timeout | Ez da RDP konexiorik ezarri. |
| TCP `192.168.20.10:22` (SSH) | Timeout | Ez da SSH konexiorik ezarri. IP konfigurazioak bi gailuak `192.168.20.0/24` sare berean erakusten zituen arren, eramangarriak LAN VLAN 10ean egon behar zuen; beraz, hau ez da LANetik egindako SSH proba. |
| TCP `1.1.1.1:443` (kanporako HTTPS egiaztapen-puntua) | Timeout | Helmuga horretara HTTPS konexioa ez da ezarri; honek bakarrik ez du Interneteko helmuga guztiak aztertzen. |
| Switch WebGUI `192.168.1.254:80/443` | Timeout bi portuetan | Kudeaketa-interfazea ez da iritsi eramangarriaren uneko `192.168.20.27` konexiotik; switcharen konfigurazioa ez da aldatu. |

## Gelan osatzeko egiaztapenak

Egin probak baimendutako gelako gailuetan bakarrik, eta jaso emaitza, ordua eta erabilitako gailua.

1. **Lehenik, LAN helbidea zuzendu/argitu:** egiaztatu eramangarria benetan LAN VLAN 10era konektatuta dagoela eta `192.168.10.x/24` helbidea, `192.168.10.1` atebidearekin, jasotzen duela. DHCP gaituta dago, baina oraindik ez da DHCP zerbitzaria identifikatu. Ez ezarri helbide estatiko bat edo aldatu switcharen konfigurazioa administratzailearen baimenik gabe; egiaztatu erabilitako adapterra, DHCP zerbitzaria eta kablearen switch-portua.
2. **VLANak:** irakurri switcharen konfigurazioan VLAN IDak eta portu esleipenak; langile mota bakoitzeko baimendutako bezero bat erabili eta haren IP/atebidea egiaztatu. Ez aldatu switch konfigurazioa egiaztapen hutsean.
3. **Mahai gaineko switchetatik sarbidea:** LAN helbidea espero dena dela baieztatu ondoren, eramangarria switch bakoitzera konektatu eta errepikatu zerbitzari-zerbitzuen eta kanporako HTTPS proba. Idatzi switcharen etiketa/portua emaitzarekin batera.
4. **OPNsense:** baieztatu gailu fisikoa komunikazio-armairuan dagoela eta LAN/WAN portuen egoera eta IPak irakurtzeko baimena duen administratzailearekin egiaztatu. Konparatu LAN `192.168.10.0/24` eta WAN `192.168.115.0/24` sareen egoera; ez da konfiguraziorik aldatu.
5. **Windows Server 2025:** baieztatu zerbitzariaren benetako IPa, eta LAN VLAN 10ean dagoen baimendutako bezero batetik hasi Escritorio virtual saioa; egiaztatu Interneteko sarbidea zerbitzarian.
6. **Ubuntu:** baieztatu zerbitzariaren benetako IPa eta SSH zerbitzuaren egoera. LAN VLAN 10eko baimendutako bezero batetik errepikatu SSH proba; ondoren egiaztatu Interneteko sarbidea zerbitzarian.

**Emaitzak gehitzeko:** bete goiko taulako egoera eta froga zutabeak probak amaitu ondoren. Gorde komandoen emaitzak edo pantaila-argazkiak txostenaren froga gisa, baina ez gehitu pasahitzik edo saio-hasierako sekreturik.
