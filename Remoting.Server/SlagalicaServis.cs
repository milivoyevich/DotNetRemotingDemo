using System;
using Remoting.Common;

namespace Remoting.Server
{
    /// <summary>
    /// Fabrika nema svoje stanje, pa je registrovana kao SingleCall:
    /// svaki poziv dobija novi objekat.
    /// </summary>
    public class SlagalicaServis : MarshalByRefObject, ISlagalicaServis
    {
        public IIgraSlagalice NovaIgra(int velicina)
        {
            if (!PravilaSlagalice.JeIspravnaVelicina(velicina))
                throw new ArgumentOutOfRangeException("velicina");

            Console.WriteLine("Slagalica: nova igra {0}x{0}", velicina);
            return new IgraSlagalice(new TablaSlagalice(velicina, new Random()));
        }
    }
}
