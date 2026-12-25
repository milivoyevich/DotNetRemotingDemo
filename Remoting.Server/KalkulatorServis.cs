using System;
using Remoting.Common;

namespace Remoting.Server
{
    /// <summary>
    /// Implementacija koju klijent nema: on zna samo za interfejs IKalkulator.
    /// </summary>
    public class KalkulatorServis : MarshalByRefObject, IKalkulator
    {
        public int Saberi(int a, int b)
        {
            Console.WriteLine("KalkulatorServis izvrsava sabiranje: {0} + {1}", a, b);
            return a + b;
        }

        public int Pomnozi(int a, int b)
        {
            Console.WriteLine("KalkulatorServis izvrsava mnozenje: {0} * {1}", a, b);
            return a * b;
        }
    }
}
