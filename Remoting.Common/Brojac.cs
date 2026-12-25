using System;
using System.Runtime.Remoting.Lifetime;
using System.Threading;

namespace Remoting.Common
{
    /// <summary>
    /// Objekat sa stanjem, za poredjenje nacina aktivacije. Server istu klasu registruje
    /// kao well-known (Singleton i SingleCall) i kao klijentski aktiviranu.
    /// Klasa je u zajednickom projektu jer klijentska aktivacija koristi "new",
    /// a za to klijentu treba sama klasa, ne samo interfejs.
    /// </summary>
    public class Brojac : MarshalByRefObject
    {
        /// <summary>Namerno kratko, da bi primer mogao da pokaze istek.</summary>
        public static readonly TimeSpan TrajanjeLease = TimeSpan.FromSeconds(5);

        private static int _brojObjekata;

        private readonly int _oznaka;
        private int _vrednost;

        /// <summary>Well-known objekte pravi Remoting i ume da pozove samo ovaj konstruktor.</summary>
        public Brojac() : this(0)
        {
        }

        /// <summary>Konstruktor sa argumentom moguc je samo uz klijentsku aktivaciju.</summary>
        public Brojac(int pocetnaVrednost)
        {
            _vrednost = pocetnaVrednost;
            _oznaka = Interlocked.Increment(ref _brojObjekata);
            Console.WriteLine("Brojac: napravljen objekat {0}, pocetna vrednost {1}", _oznaka, pocetnaVrednost);
        }

        /// <summary>Redni broj objekta na serveru; pokazuje da li dva poziva idu istom objektu.</summary>
        public int Oznaka
        {
            get { return _oznaka; }
        }

        public int Uvecaj()
        {
            return Interlocked.Increment(ref _vrednost);
        }

        public override object InitializeLifetimeService()
        {
            ILease lease = (ILease)base.InitializeLifetimeService();
            if (lease.CurrentState == LeaseState.Initial)
            {
                lease.InitialLeaseTime = TrajanjeLease;
                lease.RenewOnCallTime = TrajanjeLease;
            }
            return lease;
        }
    }
}
