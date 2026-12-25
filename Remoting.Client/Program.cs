using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using Remoting.Common;

namespace Remoting.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                TcpChannel channel = new TcpChannel();
                ChannelServices.RegisterChannel(channel, false);
                PrimerZajednickaKlasa();
                PrimerInterfejs();
                PrimeriAktivacije.Pokreni();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
                Console.WriteLine("Proverite da li je Remoting.Server pokrenut.");
            }
            Console.WriteLine("Pritisni ENTER za izlaz.");
            Console.ReadLine();
        }

        /// <summary>
        /// Implementacija je u zajednickom projektu Remoting.Common, pa je ima i klijent.
        /// </summary>
        static void PrimerZajednickaKlasa()
        {
            Console.WriteLine("1. Zajednicka klasa (Kalkulator)");
            Kalkulator udaljeni = (Kalkulator)Activator.GetObject(
                typeof(Kalkulator), "tcp://localhost:9000/Kalkulator");
            Console.WriteLine("Proxy: " + RemotingServices.IsTransparentProxy(udaljeni));
            Console.WriteLine("Rezultat: " + udaljeni.Saberi(10, 20));

            // Posledica ovog pristupa: "new" se prevodi bez greske, ali pravi lokalni
            // objekat. Racuna klijent, a server za ovaj poziv i ne zna.
            Kalkulator lokalni = new Kalkulator();
            Console.WriteLine("Sa \"new\", proxy: " + RemotingServices.IsTransparentProxy(lokalni));
            Console.WriteLine("Rezultat: " + lokalni.Saberi(10, 20));
            Console.WriteLine();
        }

        /// <summary>
        /// Klijent ima samo interfejs; implementacija (KalkulatorServis) je u Remoting.Server.
        /// </summary>
        static void PrimerInterfejs()
        {
            Console.WriteLine("2. Interfejs (IKalkulator)");
            IKalkulator udaljeni = (IKalkulator)Activator.GetObject(
                typeof(IKalkulator), "tcp://localhost:9000/KalkulatorServis");
            Console.WriteLine("Proxy: " + RemotingServices.IsTransparentProxy(udaljeni));
            Console.WriteLine("Rezultat: " + udaljeni.Saberi(10, 20));
            Console.WriteLine("Rezultat: " + udaljeni.Pomnozi(10, 20));
            Console.WriteLine();
        }
    }
}
