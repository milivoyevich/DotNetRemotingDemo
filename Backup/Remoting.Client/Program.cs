using System;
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
                Kalkulator kalkulator = (Kalkulator)Activator.GetObject(
                    typeof(Kalkulator), "tcp://localhost:9000/Kalkulator");
                int rezultat = kalkulator.Saberi(10, 20);
                Console.WriteLine("Rezultat: " + rezultat);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Greska: " + ex.Message);
                Console.WriteLine("Proverite da li je Remoting.Server pokrenut.");
            }
            Console.WriteLine("Pritisni ENTER za izlaz.");
            Console.ReadLine();
        }
    }
}
