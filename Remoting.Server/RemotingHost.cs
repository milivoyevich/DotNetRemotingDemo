using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Remoting.Lifetime;
using Remoting.Common;

namespace Remoting.Server
{
    /// <summary>
    /// Kanal i registracije objekata, nezavisno od toga ko je domacin. Koriste ga
    /// konzola (Program) i Windows servis (Remoting.WindowsService).
    /// </summary>
    public static class RemotingHost
    {
        public const int Port = 9000;

        /// <summary>Poziva se jednom, pri pokretanju procesa.</summary>
        public static void Pokreni()
        {
            // Podrazumevano je 10 s; krace je da bi primer sa istekom lease-a bio brz.
            LifetimeServices.LeaseManagerPollTime = TimeSpan.FromSeconds(1);

            TcpChannel channel = new TcpChannel(Port);
            ChannelServices.RegisterChannel(channel, false);
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(Kalkulator), "Kalkulator", WellKnownObjectMode.Singleton);
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(KalkulatorServis), "KalkulatorServis", WellKnownObjectMode.Singleton);
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(SlagalicaServis), "Slagalica", WellKnownObjectMode.SingleCall);

            // Ista klasa na tri nacina, za poredjenje aktivacije.
            // Serverska aktivacija: objekat ima poznatu adresu i pravi ga server.
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(Brojac), "BrojacSingleton", WellKnownObjectMode.Singleton);
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(Brojac), "BrojacSingleCall", WellKnownObjectMode.SingleCall);
            // Klijentska aktivacija: nema adrese objekta, pravi ga klijent sa "new".
            RemotingConfiguration.RegisterActivatedServiceType(typeof(Brojac));
        }
    }
}
