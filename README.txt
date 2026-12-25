NET Remoting demo - Visual Studio 2008 / .NET Framework 3.5
============================================================

1. Otvorite RemotingDemo.sln u Visual Studio 2008.
2. Build > Build Solution.
3. U Solution Explorer-u: desni klik na Remoting.Server > Debug > Start new instance
   (ili postavite kao Startup Project pa Ctrl+F5).
4. Dok server radi, pokrenite Remoting.Client na isti nacin.
5. Klijent redom pokrece primere i ispisuje rezultate;
   server ispisuje pozive koji su stigli do njega.

Dve implementacije kalkulatora
------------------------------
1. Zajednicka klasa: Kalkulator (Remoting.Common), adresa /Kalkulator.
   Najmanje koda, ali klijent dobija i implementaciju. Izmena logike trazi
   novi Remoting.Common i kod klijenta, a "new Kalkulator()" kod klijenta
   neprimetno racuna lokalno umesto na serveru. Primer to i pokazuje.
2. Interfejs: IKalkulator (Remoting.Common) i KalkulatorServis
   (Remoting.Server), adresa /KalkulatorServis. Klijent zna samo ugovor;
   logika se menja samo na serveru, a "new" kod klijenta nije moguc.
Oba primera su u Remoting.Client/Program.cs. Slagalica koristi drugi pristup.

WellKnownServiceType i ActivatedServiceType
-------------------------------------------
Klasa Brojac (Remoting.Common) registrovana je na serveru na tri nacina:

- WellKnownServiceType, Singleton: jedan objekat za sve klijente, stanje je
  zajednicko. Kada lease istekne, sledeci poziv pravi nov objekat od nule.
- WellKnownServiceType, SingleCall: nov objekat za svaki poziv, bez stanja.
- ActivatedServiceType: klijent pozove RegisterActivatedClientType, pa svaki
  "new Brojac(100)" pravi poseban objekat na serveru, sa svojim stanjem.
  Kada lease istekne, objekat nestaje i poziv baca RemotingException.

Well-known objekat ima adresu, nastaje tek pri prvom pozivu i ima samo
konstruktor bez argumenata. Klijentski aktiviran objekat nema poznatu adresu,
nastaje odmah pri "new" i moze da primi argumente, ali klijentu treba sama
klasa. Slagalica posebnu igru po klijentu postize bez toga: SingleCall fabrika
vraca novi MarshalByRefObject preko interfejsa.

Lease je u primeru namerno 5 s (podrazumevano je 5 minuta).
Primeri su u Remoting.Client/PrimeriAktivacije.cs.

Dva domacina: konzola i Windows servis
--------------------------------------
Kanal i registracije su u Remoting.Server/RemotingHost.cs. Koriste ih oba
domacina, pa nude iste objekte na istim adresama:

- Remoting.Server (konzola): za razvoj, pozivi se vide u prozoru.
- Remoting.WindowsService: za stalni rad. Krece sa Windows-om i radi bez
  prijavljenog korisnika. Ispis poziva se ne vidi.

Oba koriste port 9000, pa u isto vreme moze da radi samo jedan.

Instalacija servisa (Command Prompt, Run as administrator):
1. Izgradite solution u Release konfiguraciji.
2. Kopirajte sadrzaj Remoting.WindowsService\bin\Release u folder van
   korisnickog profila, npr. C:\Services\RemotingDemo. Servis radi kao
   LocalService, koji nema pristup folderu Documents ni OneDrive-u.
3. Instalirajte i pokrenite:
   %WINDIR%\Microsoft.NET\Framework64\v2.0.50727\InstallUtil.exe C:\Services\RemotingDemo\Remoting.WindowsService.exe
   net start RemotingDemo

Nova verzija: net stop RemotingDemo, zamenite fajlove, net start RemotingDemo.
Uklanjanje: net stop RemotingDemo, pa InstallUtil.exe /u sa istom putanjom.
Ako servis ne krene, razlog je u Event Viewer-u (Windows Logs > Application).
Servis se ne pokrece sa F5; za debagovanje koristite konzolu.

Veb igra Slagalica (Remoting.Web)
---------------------------------
Slagalica sa plocicama od 3x3 do 10x10. Veb aplikacija je klijent istog
Remoting servera: server mesa plocice, proverava poteze i cuva stanje igre.
Svako mesanje moze da se resi.

1. Desni klik na solution > Properties > Startup Project > Multiple startup projects.
2. Za Remoting.Server i Remoting.Web izaberite Start, pa pritisnite F5.
3. Igra se otvara na http://localhost:50935/

Adresa servera je u Remoting.Web/Web.config (kljuc SlagalicaUrl).
Igre se cuvaju u memoriji servera i nestaju kada se server ugasi.

Izgled i skripte (Remoting.Web/frontend)
- Izvori su TypeScript i SCSS sa Tailwind CSS 3, a prevodi ih Vite. Prevedeni
  fajlovi su vec u Remoting.Web/dist, pa za F5 nije potreban Node.js.
- Za prevodjenje je potreban Node.js 22.12 ili noviji (ili 20.19+).
- Posle izmene izvora ili klasa u Default.aspx, u folderu frontend pokrenite:
  npm install   (samo prvi put)
  npm run build   (provera tipova i prevodjenje)
  npm run watch   (prevodi pri svakoj izmeni; zatim osvezite stranicu)
- Azuriranje: "npm outdated" pokazuje novije verzije paketa, a "npm run update"
  ih azurira u okviru istih glavnih verzija i ponovo prevodi.
  Sam Node.js: winget install OpenJS.NodeJS.LTS (prvi put),
  winget upgrade OpenJS.NodeJS.LTS (kasnije).
- Tailwind je namerno verzija 3: verzija 4 nije predvidjena za rad sa Sass-om.
  Sass je 1.x jer Vite 8 jos ne podrzava 2.x.
- Boje svetle i tamne teme su u frontend/src/_teme.scss.

Primena .NET Remoting principa u slagalici:
- Ugovor: Remoting.Common sadrzi samo interfejse i podatke za prenos;
  implementacija je u Remoting.Server i klijent je nema.
- Aktivacija: SlagalicaServis je well-known SingleCall objekat (fabrika bez stanja).
- Pravila igre: TablaSlagalice je obicna klasa na serveru koja ne zna za
  Remoting; IgraSlagalice je samo poziva. Pravila se testiraju bez mreze.
- Prenos po referenci: IgraSlagalice je MarshalByRefObject; klijent dobija proxy.
- Prenos po vrednosti: StanjeSlagalice je [Serializable] i kopira se klijentu.
- Zivotni vek: svaka igra ima lease od 2 sata koji se produzava pri svakom pozivu.
- Kanal: TcpChannel na serveru, TcpClientChannel u veb aplikaciji.

Za drugi racunar promenite localhost u Remoting.Client/Program.cs
(i u Remoting.Web/Web.config) na IP adresu servera i otvorite TCP port 9000 na firewall-u.

Ovaj projekat je samo za lokalni test na pouzdanoj mrezi.
.NET Remoting je zastarela tehnologija, nije za javno izlaganje.

Ako Visual Studio prijavi da nema .NET Framework 3.5 targeting pack,
instalirajte odgovarajuce razvojne komponente za VS2008.
