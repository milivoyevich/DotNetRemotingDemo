using System;
using System.Runtime.Remoting;
using System.Threading;
using Remoting.Common;

namespace Remoting.Client
{
    /// <summary>
    /// Poredjenje serverske aktivacije (WellKnownServiceType: Singleton i SingleCall)
    /// i klijentske aktivacije (ActivatedServiceType), nad istom klasom Brojac.
    /// </summary>
    static class PrimeriAktivacije
    {
        private const string AdresaServera = "tcp://localhost:9000";

        public static void Pokreni()
        {
            // Od ove registracije "new Brojac(...)" u klijentu pravi objekat na serveru.
            RemotingConfiguration.RegisterActivatedClientType(typeof(Brojac), AdresaServera);

            PrimerSingleton();
            PrimerSingleCall();
            PrimerKlijentskaAktivacija();
            PrimerZivotniVek();
        }

        /// <summary>Jedan objekat za sve klijente: oba proxy-ja dele stanje.</summary>
        private static void PrimerSingleton()
        {
            Console.WriteLine("3. WellKnownServiceType, Singleton");
            Brojac prvi = DajWellKnown("BrojacSingleton");
            Brojac drugi = DajWellKnown("BrojacSingleton");
            Uvecaj("prvi", prvi);
            Uvecaj("prvi", prvi);
            Uvecaj("drugi", drugi);
            Console.WriteLine();
        }

        /// <summary>Nov objekat za svaki poziv: stanje se ne pamti.</summary>
        private static void PrimerSingleCall()
        {
            Console.WriteLine("4. WellKnownServiceType, SingleCall");
            Brojac brojac = DajWellKnown("BrojacSingleCall");
            Uvecaj("brojac", brojac);
            Uvecaj("brojac", brojac);
            Console.WriteLine();
        }

        /// <summary>Svaki "new" pravi poseban objekat na serveru, sa svojim stanjem.</summary>
        private static void PrimerKlijentskaAktivacija()
        {
            Console.WriteLine("5. ActivatedServiceType");
            Brojac prvi = new Brojac(100);
            Brojac drugi = new Brojac(200);
            Console.WriteLine("Proxy: " + RemotingServices.IsTransparentProxy(prvi));
            Uvecaj("prvi", prvi);
            Uvecaj("prvi", prvi);
            Uvecaj("drugi", drugi);
            Console.WriteLine();
        }

        /// <summary>
        /// Kada lease istekne, Singleton se pri sledecem pozivu pravi iznova i gubi stanje,
        /// a klijentski aktiviran objekat vise ne postoji i poziv ne uspeva.
        /// </summary>
        private static void PrimerZivotniVek()
        {
            Console.WriteLine("6. Zivotni vek (lease {0} s)", Brojac.TrajanjeLease.TotalSeconds);
            Brojac singleton = DajWellKnown("BrojacSingleton");
            Brojac aktiviran = new Brojac(100);
            Uvecaj("Singleton", singleton);
            Uvecaj("aktiviran", aktiviran);

            Console.WriteLine("Cekanje da lease istekne...");
            Thread.Sleep(Brojac.TrajanjeLease + TimeSpan.FromSeconds(3));

            Uvecaj("Singleton", singleton);
            try
            {
                Uvecaj("aktiviran", aktiviran);
            }
            catch (RemotingException ex)
            {
                Console.WriteLine("aktiviran: objekat vise ne postoji ({0})", ex.Message);
            }
            Console.WriteLine();
        }

        // Kod well-known objekata Activator.GetObject pravi samo proxy, bez poziva servera.
        // Objekat nastaje na serveru tek pri prvom pozivu metode.
        private static Brojac DajWellKnown(string uri)
        {
            return (Brojac)Activator.GetObject(typeof(Brojac), AdresaServera + "/" + uri);
        }

        private static void Uvecaj(string naziv, Brojac brojac)
        {
            // Vrednost i oznaka su dva odvojena poziva, pa ih kod SingleCall-a
            // obradjuju dva razlicita objekta.
            int vrednost = brojac.Uvecaj();
            Console.WriteLine("{0}: vrednost {1}, objekat {2}", naziv, vrednost, brojac.Oznaka);
        }
    }
}
