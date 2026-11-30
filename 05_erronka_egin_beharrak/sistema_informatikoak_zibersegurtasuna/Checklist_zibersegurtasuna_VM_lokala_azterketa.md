# Erronka 1 — zibersegurtasun checklistaren egoera

## Azterketa-esparrua

- **Data:** 2026-11-30.
- **Aztertutakoa:** ordenagailu eramangarriko VirtualBox konfigurazioa, hiru VMak, OPNsense WebGUIko arauak eta NAT, eta proiektuaren dokumentazioa. Ondoren, erabiltzailearen baimenarekin VM lokaleko konfigurazioa ere egokitu da.
- **Aztertutako VMak:** `Erronka-OPNsense`, `Erronka-Ubuntu` eta `Erronka-WinServer2025`.
- **Aztertu gabe:** 2104 gelako sarea, armairuko OPNsense PCa, MiniPCa, mahaiko switchak eta Wi-Fi sarbide-puntua. Ezin dira etxetik egiaztatu.
- **Muga:** ez dira 2104 gelako sistemak edo Windows 11 bezeroa aztertu. Hasieran `pfctl` kontsulta huts egin zuen shellaren sintaxiagatik; gero zuzeneko kernel-arauak eta PF egoera egiaztatu dira.

## Egoera-ikurrak

- **Egiaztatua ostalarian:** ordenagailu eramangarrian zuzenean egiaztatu da; ez du gonbidatu barruko zerbitzua frogatzen.
- **Egiaztatua VM barruan:** SSH bidez zerbitzuaren edo konfigurazioaren benetako egoera ikusi da; proba funtzionalaren emaitza aparte adierazten da.
- **Dokumentatua:** proiektu-fitxategietan diseinu edo prozedura gisa ageri da; ez dago horrek bakarrik benetan ezarrita edo probatuta dagoela frogatzen.
- **Partziala:** konfigurazioaren zati bat baieztatu da, baina checklistaren betekizun osoa ez.
- **Egiaztatu gabe:** eskura dagoen informazioak ez du ezarpena edo funtzionamendua frogatzen.
- **Gelakoa:** ordenagailu eramangarritik egiaztatu ezin den azpiegitura fisikoa da.

## Makina birtualean zuzenean egiaztatutakoak

VirtualBox-ek hiru `Erronka-*` VMak **martxan** erakusten ditu. Ostalariaren konfigurazioan sare hauek daude:

| VM | VirtualBox sareak | NAT bidezko ostalari-portuak | Emaitza |
|---|---|---|---|
| `Erronka-OPNsense` | `intlan` eta `intdmz` | SSH `2231`, WebGUI `8443` (eta `8080`) | VM martxan eta SSH saioa egiaztatuta; LAN `192.168.10.1/24`, DMZ `192.168.20.1/24` eta WAN `10.0.2.15/24`. |
| `Erronka-WinServer2025` | `intlan` | RDP `3391`, SSH `2232`, MySQL `3309` | Windows Server 2025 martxan eta SSH saioa egiaztatuta; LAN IPa `192.168.10.10/24`. |
| `Erronka-Ubuntu` | `intdmz` | SSH `2230`, Web `8088`, API `5051` | Ubuntu 26.04.1 LTS martxan eta SSH saioa egiaztatuta; DMZ IPa `192.168.20.10/24`. |

LAN (`intlan`) eta DMZ (`intdmz`) VirtualBox sare bereiziak konfiguratuta daude. `intlan` sarean, LAN etiketa gabeaz gain, lau langile-VLAN etiketatu sortu dira; xehetasunak hurrengo atalean daude. Taulan aipatutako portu-forwardak `127.0.0.1` helbidera lotuta daude. `192.168.1.130:5050` helbiderako API forwarda Ubuntutik OPNsense VMra mugitu da. Konfigurazioak bakarrik ez du kanpoko sarbidearen funtzionamendua frogatzen.

OPNsense-ren `8443` atakak HTTP `403` eman zuen lehenago probatutako helbidean; ondoren WebGUI-n saioa hasi eta arau-zerrendak irakurri dira. Jatorrizko saiakeretan SSH autentifikazioa huts egin ondoren, hiru VM-etara sartzea lortu da.

### Hasierako zerbitzu eta sare-probak

Taula honek **aldaketen aurreko** egoera jasotzen du; ondorengo zuzenketak hurrengo atalean daude.

| Proba edo kontsulta | 2026-11-30eko emaitza | Interpretazioa |
|---|---|---|
| Ubuntu: `systemctl is-active ssh apache2 mysql docker jatetxea-api` | SSH, MySQL, Docker eta `jatetxea-api` aktibo; ostalariaren Apache zerbitzua inaktibo | Apache Docker edukiontzi batean martxan dago, ez ostalariaren systemd zerbitzuan. |
| Ubuntu: `docker ps` eta Apache edukiontziko bertsioa | Web, API, phpMyAdmin eta Adminer edukiontziak martxan; web edukiontzian Apache 2.4.71 | Edukiontzien egoerak ez du webgune edo API osoa ondo funtzionatzen dela frogatzen. |
| Ubuntu: phpMyAdmin eta Adminer HTTP | `10.0.2.15:8081` eta `10.0.2.15:8082`: HTTP `200` | Interfazeek erantzuten dute; ez da datu-baseko saioa edo eragiketa probatu. |
| Ubuntu: web `127.0.0.1:80` | HTTP eskaerak 4 segundoan timeout | Web edukiontzia martxan egon arren, probatutako eskaera ez da garaiz osatu. |
| Ubuntu: API `127.0.0.1:5050/health` | HTTP `503` | APIak erantzuten du, baina osasun-probak huts egin du; ezin da datu-basearekiko funtzionamendua ontzat eman. |
| Ubuntu: API `127.0.0.1:5000/health` | HTTP `200`, `Healthy`, datu-basea `Connected` | Beste API instantzia batek osasun-proba gainditu du. Horrek ez du bi APIen datu-basea edo edukia bera denik frogatzen. |
| Ubuntu: `jatetxea_api_dmz` edukiontziko DB helburua | Konexio-konfigurazioak `192.168.10.19:3306` erabiltzen du; APIak `MySqlException` adierazten du osasun-proban | Helburua ez dator bat Windows VMko egiaztatutako `192.168.10.10` LAN IParekin. Ezin da kausa hori bakarrik dela baieztatu; DB egokia eta sarbide-baimenak zehaztu behar dira. |
| Windows LAN → Ubuntu DMZ | Web `192.168.20.10:80`: timeout; API `192.168.20.10:5050/health`: HTTP `503` | API atakara iristen da, baina osasun-proba ez dago ondo; web eskaera ez da garaiz osatu. |
| Ubuntu DMZ → Windows LAN | Proxy gabe eta jatorri `192.168.20.10` erabiliz `http://192.168.10.10/`: HTTP `200`; ibilbidea `192.168.20.1` bidez | DMZtik LANeko HTTP zerbitzurako konexioa **baimenduta dagoela behatu da**. Ez dator bat dokumentatutako DMZ→LAN blokeo osoarekin. Ez ditu beste portuak edo arau guztiak frogatzen. |
| Ubuntu DMZ → Windows LAN, TCP proba zuzena | `192.168.20.10` iturburutik `192.168.10.10` helburura `53`, `80`, `3306`, `3389` eta `445` portuetan TCP konexioa ireki da | DNS, HTTP, MySQL, RDP eta SMB ataketara konexioa dago; ez da autentifikaziorik edo aplikazio-mailako eragiketarik egin. |
| Ubuntu DMZ → OPNsense DMZ | `ping 192.168.20.1`: erantzuna | DMZ interfazeen arteko oinarrizko IP konektibitatea badago. |
| Windows Server: zerbitzuak eta rolak | ADWS, DHCPServer, DNS, MySQL84, W3SVC eta WinDefend martxan; AD DS, DHCP, DNS eta Web-Server instalatuta | Zerbitzu eta rolen egoera egiaztatuta, ez bezero guztietatik duten funtzionamendua. |
| Windows Server: AD eta GPO | `jatetxea.local`: 19 erabiltzaile, 58 talde, 8 OU; bi GPO lehenetsiak ageri dira eta domeinu-kontrolatzailean aplikatuta daude | Ez da GPO pertsonalizaturik ageri; ez da erabiltzaile/lanpostuen gaineko aplikazioa egiaztatu. |
| Windows Server: DHCP eta DNS | `Jatetxea-LAN` esparrua aktibo, `192.168.10.100–200`; `jatetxea.local` DNS zona primarioa. Windows zerbitzarian DNS kontsultak `192.168.10.10` eta NATeko `10.0.2.15` itzuli ditu | DNS lokalki erantzuten du; NAT helbidea LAN bezeroentzat egokia den berrikusi behar da. DHCP bezero baten esleipena ez da probatu. |
| Windows Server: Defender eta suebakia | Antibirusa eta denbora errealeko babesa aktibo; sinadurak 2026-11-30 01:53 eguneratuta. Domain/Private/Public suebaki-profilak gaituta | Egoera hori Windows Server VM honi bakarrik dagokio. |
| Ubuntu: eguneraketak eta antibirusa | `apt list --upgradable`-ek 183 pakete zerrendatu ditu; `clamav-daemon` inaktibo | Pakete-zerrendaren freskotasuna ez da egiaztatu. ClamAV inaktibo egoteak ez du frogatzen beste antibirusik ez dagoenik. |

**Hasierako sare-bidearen oharra:** bi VMek `10.0.2.2` NAT atebidea erabiltzen zuten Internetera, OPNsense saihestuz. Bide horiek gero aldatu dira; ikus hurrengo atala.

### OPNsense WebGUI: irakurritako arauak eta NAT

2026-11-30ean WebGUIko `Firewall → Rules` zerrenda eta NAT zerrendak lehenik irakurketa hutsez kontsultatu ziren. Taula hau **hasierako arauen** erregistroa da; gero arau berriak konfiguratu eta aplikatu dira.

| Zerrendan ageri dena | Behaketa |
|---|---|
| LAN IPv4 eta IPv6: LAN sarea → edozein, baimendu | LANetik irteten den trafikoa oro har baimentzeko arauak ageri dira; LAN→DMZ zerbitzuetarako beste arau bat ere badago. |
| WAN: “Management: Allow WebGUI and SSH from Host” | Deskribapenak kudeaketa dio, baina zerrendako jatorri, helburu, protokolo eta portu eremuak edozein gisa ageri dira. Arauaren xehetasun eta benetako eragina berrikusi behar dira; ez da kanpotik sarbidea probatu. |
| DMZ `192.168.20.10` → `192.168.10.19`, TCP `3306` eta TCP/UDP `53` | MySQL eta DNSrako salbuespenak zerrendatzen dira. Egiaztatutako Windows Server LAN helbidea `192.168.10.10` da, ez `192.168.10.19`; helburua eta xedea berrikusi behar dira. |
| DMZ sarea → LAN sarea, blokeatu | Blokeo-araua zerrendan ageri da, baina DMZtik `192.168.10.10` helburura hainbat TCP konexio arrakastatsu behatu dira. Aplikatutako arauak, ordena eta egoera-taula egiaztatu behar dira; oraindik ez da kausa identifikatu. |
| DMZ sarea → edozein, baimendu | Internet baimentzeko izendatutako arauaren helburu eta portu eremuak edozein gisa ageri dira. Blokeo-arauarekin duen ordena eta portaera berrikusi behar dira. |
| Destination NAT, WAN | `80 → 192.168.20.10:80` eta `5050 → 192.168.20.10:5050` arauak zerrendatzen dira. Kanpotik ez dira probatu; zerrendatutako NAT arauek bakarrik ez dute firewall baimena edo zerbitzuaren osasuna frogatzen. |
| Source NAT, WAN | LAN, loopback eta DMZ sareetarako WAN helbideranzko arau automatikoak zerrendatzen dira. Trafikoak OPNsense zeharkatu behar du NAT horiek erabiltzeko. |

### 2026-11-30: VM lokaletan egindako zuzenketak

Erabiltzaileak Windows Serverreko datu-basea erabiltzea eta DMZtik hara MySQL/DNS salbuespen zehatzak baimentzea aukeratu du. Ez da gelako sistema aldatu.

- **OPNsense PF:** `pfctl -si`-k hasieran `Disabled` erakutsi zuen; horrek azaltzen du zerrendatutako blokeo-arauak ez aplikatzea. Arauak prestatu, aplikatu eta `Enabled` egoera egiaztatu da. Kudeaketa mantentzeko, VirtualBox NAT ostalaritik SSH eta WebGUI soilik onartzeko arauak gehitu dira.
- **DMZ → LAN:** `192.168.20.10 → 192.168.10.10` TCP `3306` eta TCP/UDP `53` baimentzen dira; gainerako DMZ → LAN trafikoa blokeatzen da. TCP `53` eta `3306` konektatu dira; TCP `80`, `3389` eta `445` denbora-mugara iritsi dira. DNS UDP kontsulta ere erantzun da. TCP timeoutak ez du bere kabuz zein osagaik blokeatu duen frogatzen, baina aktibatutako PF arauekin bat dator.
- **LAN → DMZ:** Ubuntu zerbitzariko SSH, web eta API portuak onartzen dira; gainerako portuak blokeatzen dira. Windowsen TCP `22`, `80`, `5000` eta `5050` konektatu dira; TCP `3306` timeout eman du.
- **DMZ → Internet:** DNS (`53` TCP/UDP), HTTP (`80` TCP) eta HTTPS (`443` TCP) baimendu eta gainerakoa blokeatu da. TCP `443` kanporako konexioa probatu da.
- **APIa eta weba:** Ubuntu VMko Compose fitxategian APIaren datu-baseko helburua `192.168.10.19`-tik `192.168.10.10`-era aldatu eta API edukiontzia birsortu da. Aurretik egiaztatu da lehendik zituen kredentzialek Windowsen datu-basean 21 taula ikus ditzaketela. Ondoren, APIaren `/health` eta webaren HTTP probek `200` eman dute. Ez da datu-baserik ezabatu edo migratu.
- **Ubuntu Interneteko bidea:** Netplanen konfigurazio iraunkorrak default IPv4 bidea `192.168.20.1` OPNsense-ra zuzentzen du; NAT txartelaren IPv6 default bidea desgaitu da. SSH kudeaketa lokala mantendu da. DNS ebazpena eta kanporako TCP `443` egiaztatu dira.
- **Windows Interneteko bidea:** default IPv4 bideak `192.168.10.1` OPNsense erabiltzen du, bai uneko bai konfigurazio iraunkorreko ibilbide-metrikekin. Kanporako TCP `443` egiaztatu da. NAT txartelean IPv6 default bideak ez erabiltzeko ezarpena aktibo eta iraunkor dago; IPv6 kanporako ibilbide-probak huts egin du.
- **Babeskopiak:** benetako `/conf/config.xml` eta Ubuntu VMko Compose fitxategiaren aurreko bertsioa saioaren biltegian zifratuta gorde eta egiaztatu dira. OPNsense WebGUIko lehen deskargatutako historiako kopia ez zetorren bat uneko konfigurazioarekin; ez da leheneratu.
- **OPNsense WAN bidezko APIa:** lehen proba timeout izan zen. Ubuntu-k VirtualBox NAT helbiderako erantzuna bere NAT interfazetik bidaltzen zuela ikusi da; horretarako, OPNsensen source NAT arau mugatua gehitu da (`10.0.2.2` → `192.168.20.10:5050`, DMZ interfazean), jatorria DMZ atebidearen helbidera itzultzeko. OPNsense WANera aldi baterako `127.0.0.1:5052` forwardarekin APIaren `/health` probak HTTP `200` eman du; probako forwarda ezabatu da. Honek ez du kanpoko Wi-Fi bezero baten sarbidea frogatzen.
- **Wi-Fi API forwarda:** erabiltzaileak hala baimenduta, `192.168.1.130:5050` forwarda Ubuntu VMtik kendu eta OPNsense VMra mugitu da; bi VM-en VirtualBox konfigurazio iraunkorretan egiaztatu da. Ondoren OPNsense WAN bidezko aldi baterako localhost probak HTTP `200` eman du eta probako forwarda kendu da. `192.168.1.130` helbidea une honetan ez dago ostalarian, eta ez da beste gailu batetik probatu; beraz, helbide horretako benetako Wi-Fi sarbidea egiaztatzeke dago.
- **Ostalari lokaleko salbuespena:** Ubuntu VMko `127.0.0.1:5051 → 5050` API forward zuzena mantendu da garapen/kudeaketa lokalerako; OPNsense saihesten du, baina localhostera mugatuta dago. Aurreko Wi-Fi forward zuzena, aldiz, kendu da.

### 2026-11-30: langileen VLANak VM lokalean

OPNsensen benetako 802.1Q interfazeak sortu dira: **30 administrazioa**, **40 sukaldea**, **50 biltegia** eta **60 zerbitzariak/barra**, hurrenez hurren `192.168.30.0/24`, `192.168.40.0/24`, `192.168.50.0/24` eta `192.168.60.0/24` sareekin. Sare bakoitzaren atebidea `.1` da. Windows Server DHCPk `.100–.199` tarteak, DNS eta domeinua ematen ditu; OPNsensek lau DHCP relay ditu.

VLANetako proba-bezeroek DHCP leasea, DNS eta AD SRV erantzuna, AD TCP `53`, `88`, `135`, `389`, `445`, APIaren HTTP `200` eta kanpoko HTTPS erantzuna lortu dituzte. Lau VLANen arteko 12 TCP noranzkoak ez dira konektatu; administrazioak Ubuntu SSH eta Windows RDP atakak ireki ditu, eta beste hiru VLANek ez. Proba-bezeroen aldi baterako sare-izenguneak, txartela, NetworkManager profila eta DHCP leaseak kendu dira. Ubuntu berrabiarazi ondoren APIak eta webak HTTP `200` eman dute.

Windowsen NAT interfazearen DNS erregistro automatikoa desgaitu da eta NAT IPa zuten domeinu-erregistroak kendu dira; DNS erregistroak berritu ondoren domeinuak `192.168.10.10` itzuli du. Ez da benetako Windows bezeroa domeinuan sartu edo GPO aplikaziorik probatu.

**Muga:** `intlan` ez da VLAN-aware switch kudeatu bat; trunkera konektatutako VM batek VLAN etiketa alda dezake. Probek bideratutako VLANen arteko arauak frogatzen dituzte, baina ez dute erabiltzaileei portuka VLAN bat esleitzea edo etiketa-faltsutzea saihestea frogatzen. Xehetasunak [sare-topologian](../../02_azpiegitura_birtuala/erronka_egitura/doc/01_sare_topologia_eta_azpiegitura.md) eta [segurtasun-matrizean](../../02_azpiegitura_birtuala/erronka_egitura/doc/02_opnsense_suebakia_eta_segurtasun_matrizea.md) daude.

**Kredentzialen oharra:** [VMen README dokumentuan](../../02_azpiegitura_birtuala/erronka_egitura/README.md) sarbide-kredentzialak testu arruntean daude. Berrikusi nork ikus ditzakeen eta ordezkatu esposizioa egon bada; ez kopiatu kredentzialak txosten honetara.

## Checklistaren puntuz puntuko egoera

### 1. Sare-azpiegitura eta hedapena — 2104 gela

| Checklistaren puntua | Egoera | Oharrak |
|---|---|---|
| Langile mota bakoitzarentzako VLAN bereizia | **VMn partzialki egiaztatua / gelakoa egiaztatu gabe** | Lau 802.1Q VLAN sortu eta proba-bezeroekin bideratzea eta arauak egiaztatu dira. Switch birtualak ez ditu access portuak edo VLAN etiketen aurkako babesa betearazten; langileen benetako bezeroak eta 2104 gelako VLANak egiaztatzeke daude. |
| Mahai gaineko switch bakoitzetik zerbitzarietarako eta Interneterako konexioa | **Gelakoa** | Switchen eta gelako konexioen proba fisikoa behar da. |
| OPNsense PC-zerbitzarian muntatuta, LAN/WAN oinarrizko konfigurazioarekin | **Gelakoa** | OPNsense VM bat martxan dago eramangarrian; ez da armairuko PCa edo haren konfigurazioa aztertu. |
| Windows Server 2025 gelan, Internet eta Escritorio virtual sarbidearekin | **Gelakoa** | Eramangarriko Windows Server VMaren RDP ataka irekita dago; ez du gelako zerbitzaria, Internet edo erabiltzaile-ekipoetako sarbidea egiaztatzen. |
| Ubuntu zerbitzaria gelan, Internet eta SSH sarbidearekin | **Gelakoa** | Eramangarriko Ubuntu VMaren SSH ataka irekita dago; ez du gelako zerbitzaria edo haren Internet-konexioa egiaztatzen. |

### 2. Zerbitzarien azpiegitura — MiniPCa eta VirtualBox

| Checklistaren puntua | Egoera | Oharrak |
|---|---|---|
| Linux zerbitzaria MiniPCan eta VirtualBoxen muntatuta eta martxan | **Partziala** | VirtualBoxeko Ubuntu 26.04.1 LTS martxan eta SSH bidez egiaztatuta; MiniPCa aztertu gabe. |
| Linux zerbitzaria: Apache, APIa eta phpMyAdmin eta/edo MySQL Workbench | **Partziala** | Apache eta API edukiontziak martxan, phpMyAdmin-ek HTTP `200` erantzun du; zuzenketen ondoren API osasun-probak eta webak ere HTTP `200` eman dute. Ez da phpMyAdmin-en DB saioa probatu. Ostalariaren web NAT portua `8088 → 80` da. |
| Windows Server 2025: MySQL, DHCP, DNS, AD, weba eta DB zerbitzua aktibo | **Partziala** | Windows VMn zerbitzuak aktibo, DBko 21 taula zenbatu eta lau VLANetako DHCP lease eta DNS kontsultak probatu dira; MiniPCa probatu gabe dago. MySQL Ubuntu-n ere aktibo dago; [zerbitzarien dokumentazioa](../../02_azpiegitura_birtuala/erronka_egitura/doc/03_zerbitzarien_arkitektura_eta_rolak.md) eta [ingurune birtualaren arkitektura](../../02_azpiegitura_birtuala/1T_Jatetxea_Entorno_Birtuala/doc/01_arkitektura_eta_makina_birtualak.md) ez datoz bat aurreikusitako kokapenaz. |
| Domeinuaren kudeaketa: erabiltzaileak, taldeak eta GPOak sortu eta aplikatuta | **Partziala** | Erabiltzaileak, taldeak eta OUak existitzen dira. Bi GPO lehenetsiak domeinu-kontrolatzailean aplikatuta daude; ez da GPO pertsonalizaturik ageri, ezta erabiltzaile/lanpostuen gaineko aplikazioa frogatu ere. |

### 3. Segurtasun perimetrala eta haririk gabeko sarea

| Checklistaren puntua | Egoera | Oharrak |
|---|---|---|
| OPNsense: LAN→Internet, DMZ→Internet, LAN→DMZ eta DMZ→LAN arauak konfiguratu eta egiaztatuta | **Partzialki egiaztatua** | PF gaituta eta arauak aplikatuta daude. Bi VMek TCP `443` bidez Interneterako bidea probatu dute; LAN→DMZ eta DMZ→LAN zenbait portutan baimenak eta timeoutak probatu dira. DMZ→LAN MySQL/DNS salbuespen mugatuak daude. OPNsense WAN bidezko APIa ostalaritik HTTP `200` probatu da; benetako Wi-Fi proba falta da. Localhosteko forward zuzenek OPNsense saihesten dute. |
| OPNsense arauen justifikazio teknikoa dokumentatuta | **Dokumentatua / partziala** | [Segurtasun-matrizeak](../../02_azpiegitura_birtuala/erronka_egitura/doc/02_opnsense_suebakia_eta_segurtasun_matrizea.md) jatorrizko diseinua eta VM lokaleko salbuespenak bereizten ditu. Gelako benetako arauak eta entrega-formatua egiaztatu behar dira. |
| Wi-Fi sarea instalatuta eta martxan | **Gelakoa** | Sarbide-puntua eta Wi-Fi zerbitzua fisikoki probatu behar dira. |
| Wi-Fi instalazioaren eta parametroen Word dokumentua | **Egiaztatu gabe** | Aztertutako biltegian ez da Wi-Fi konfigurazioari buruzko Word entregarik aurkitu. Markdown dokumentazioa egotea ez da eskatutako Word entrega. |

### 4. Erabiltzaileen ekipoak eta mantentze-lanak

| Checklistaren puntua | Egoera | Oharrak |
|---|---|---|
| Windows 11 bezero birtualizatua, Office, LibreOffice eta konprimitzaileekin | **Egiaztatu gabe** | VirtualBoxen `Windows-11` izeneko VM bat erregistratuta dago; ez da egoera, sistema barruko instalaziorik edo aplikaziorik egiaztatu. |
| Windows 11 bezeroan berreskuratze-puntuak eta 2FA | **Egiaztatu gabe** | Ez da horren inguruko dokumentazio edo konfigurazio-frogarik aurkitu. |
| Ekipo guztietako sistema eta software eguneratuta | **Partziala / berrikusteko** | Ubuntu-n eskuragarri dauden pakete-zerrendaren arabera 183 eguneraketa daude; zerrendaren freskotasuna egiaztatu gabe. Beste sistemak eta gelako ekipoak egiaztatu gabe. |
| Ekipo guztietan antibirusa instalatuta, eguneratuta eta aktibo | **Partziala** | Windows Server VMn Defender aktibo eta sinadurak 2026-11-30ean eguneratuta; Ubuntu-n ClamAV daemon inaktibo, baina beste antibirusen egoera ezezaguna. Gainerako ekipoak aztertu gabe. |

### 5. Enpresako segurtasun-dokumentazioa

| Checklistaren puntua | Egoera | Oharrak |
|---|---|---|
| Enpresako segurtasun-politika Word formatuan idatzita eta entregatuta | **Egiaztatu gabe** | Aztertutako biltegian ez da segurtasun-politikaren Word dokumenturik aurkitu. |

## Ondorio laburra

Eramangarriko **hiru zerbitzari-VMak martxan** daude. OPNsense PF aktibatu, sare-arauak aplikatu, bi zerbitzarien Interneteko bideak OPNsense-ra zuzendu eta APIaren datu-baseko helburua zuzendu dira. Lau langile-VLAN, DHCP relay eta suebaki-arauak konfiguratu eta proba-bezeroekin egiaztatu dira; portu-mailako VLAN babesa eta benetako Windows bezeroa falta dira. APIaren osasun-probak eta webak HTTP `200` eman dute.

**Lehentasunez berrikustekoak:** OPNsense WAN bidezko APIa ostalaritik probatuta dago, baina `192.168.1.130` helbidetik eta Wi-Fi bezero batetik ez. Localhosteko forward zuzenek OPNsense saihesten dute. VLAN trunkerako access-portu isolamendua falta da, eta Ubuntu-ren eguneraketak berrikusteko daude. Arau zahar zabalak konfigurazioan mantentzen dira, arau berri lehenetsien atzean; ez dira garbitu. OPNsense/Windows berrabiarazte ondorengo funtzionamendua, Windows 11 eta gelako instalazioak egiaztatu gabe daude.

## Arratsaldeko egiaztapenerako

1. 2104 gelan switch bakoitzetik zerbitzarietara/Internetera konektatu eta emaitzak jaso.
2. Armairuko OPNsense PCa, WAN/LAN konexioak eta oinarrizko nabigazioa egiaztatu.
3. Gelako Windows Server-en eta Ubuntun saioa hasi, zerbitzuen egoera eta Internet egiaztatu.
4. VLANak eta Wi-Fi sareak benetako switch/sarbide-puntuan egiaztatu; langile moten VLAN eskakizuna banan-banan alderatu.
5. OPNsense-ko arauak konfigurazio errealetik berrikusi eta LAN/DMZ/WAN noranzko bakoitza probatu.
6. Word entregak (Wi-Fi konfigurazioa eta enpresako segurtasun-politika) bilatu edo prestatu.
7. VMko access-portu isolamendua ezarri; Windows bezeroa dagokion VLANera konektatu, domeinu-elkartzea eta GPOak probatu. APIaren Wi-Fi sarbidea, OPNsense/Windows berrabiarazte ondorengo iraunkortasuna eta Windows 11 aplikazioak/berreskuratzea/2FA ere egiaztatu.

**Markatzeko irizpidea:** checklistaren oharrean esaten den bezala, elementu bat egiaztatu edo dagokion dokumentua amaitu ondoren bakarrik markatu.
