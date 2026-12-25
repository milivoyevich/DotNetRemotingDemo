using System;

namespace Remoting.Server
{
    /// <summary>Konzolni domacin, za razvoj: pozivi se vide u prozoru.</summary>
    class Program
    {
        static void Main(string[] args)
        {
            RemotingHost.Pokreni();

            Console.WriteLine("Remoting server je pokrenut na TCP portu {0}.", RemotingHost.Port);
            Console.WriteLine("Pritisni ENTER za izlaz.");
            Console.ReadLine();
        }
    }
}
