using System;

namespace Remoting.Common
{
    public class Kalkulator : MarshalByRefObject
    {
        public int Saberi(int a, int b)
        {
            Console.WriteLine("Server izvrsava sabiranje: {0} + {1}", a, b);
            return a + b;
        }

        public int Pomnozi(int a, int b)
        {
            return a * b;
        }
    }
}
