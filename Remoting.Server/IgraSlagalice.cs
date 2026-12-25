using System;
using System.Runtime.Remoting.Lifetime;
using Remoting.Common;

namespace Remoting.Server
{
    /// <summary>
    /// Udaljeni objekat jedne igre. Brine samo o onome sto donosi Remoting: zivotnom
    /// veku, istovremenim pozivima i prenosu stanja. Pravila su u klasi TablaSlagalice.
    /// </summary>
    public class IgraSlagalice : MarshalByRefObject, IIgraSlagalice
    {
        private static readonly TimeSpan TrajanjeNeaktivneIgre = TimeSpan.FromHours(2);

        // Remoting izvrsava pozive na vise niti, pa svaki pristup tabli ide kroz lock.
        private readonly object _brava = new object();
        private readonly TablaSlagalice _tabla;

        public IgraSlagalice(TablaSlagalice tabla)
        {
            _tabla = tabla;
        }

        /// <summary>
        /// Zivotni vek igre odredjuje lease: svaki poziv ga produzava, a kada istekne,
        /// Remoting odbacuje objekat i igra nestaje iz memorije.
        /// </summary>
        public override object InitializeLifetimeService()
        {
            ILease lease = (ILease)base.InitializeLifetimeService();
            if (lease.CurrentState == LeaseState.Initial)
            {
                lease.InitialLeaseTime = TrajanjeNeaktivneIgre;
                lease.RenewOnCallTime = TrajanjeNeaktivneIgre;
            }
            return lease;
        }

        public StanjeSlagalice VratiStanje()
        {
            lock (_brava)
            {
                return NapraviStanje();
            }
        }

        public StanjeSlagalice Pomeri(int polje)
        {
            lock (_brava)
            {
                if (_tabla.Pomeri(polje) && _tabla.Slozena)
                    Console.WriteLine("Slagalica: slozena {0}x{0}, broj poteza {1}",
                        _tabla.Velicina, _tabla.BrojPoteza);
                return NapraviStanje();
            }
        }

        private StanjeSlagalice NapraviStanje()
        {
            return new StanjeSlagalice
            {
                Velicina = _tabla.Velicina,
                Polja = _tabla.VratiPolja(),
                BrojPoteza = _tabla.BrojPoteza,
                Slozena = _tabla.Slozena
            };
        }
    }
}
