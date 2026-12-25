using System;

namespace Remoting.Server
{
    /// <summary>
    /// Pravila slagalice: mesanje, potezi i provera da li je slozena.
    /// Obicna klasa koja ne zna za Remoting, mrezu ni niti; o tome brine IgraSlagalice.
    /// </summary>
    public class TablaSlagalice
    {
        private readonly int _velicina;
        private readonly int[] _polja;
        private int _brojPoteza;

        /// <param name="velicina">Broj polja po strani, najmanje 2.</param>
        /// <param name="random">Izvor slucajnosti; isti seed daje isti raspored.</param>
        public TablaSlagalice(int velicina, Random random)
        {
            if (velicina < 2)
                throw new ArgumentOutOfRangeException("velicina");
            if (random == null)
                throw new ArgumentNullException("random");

            _velicina = velicina;
            _polja = Promesaj(velicina, random);
        }

        public int Velicina
        {
            get { return _velicina; }
        }

        public int BrojPoteza
        {
            get { return _brojPoteza; }
        }

        public bool Slozena
        {
            get { return JeSlozena(_polja); }
        }

        /// <summary>Kopija polja po redovima, sleva nadesno; 0 je prazno polje.</summary>
        public int[] VratiPolja()
        {
            return (int[])_polja.Clone();
        }

        /// <summary>
        /// Pomera plocicu sa datog polja ka praznom polju, zajedno sa svim plocicama
        /// izmedju njih. Vraca false, bez izmene, ako potez nije dozvoljen.
        /// </summary>
        public bool Pomeri(int polje)
        {
            if (Slozena || polje < 0 || polje >= _polja.Length)
                return false;

            int prazno = Array.IndexOf(_polja, 0);
            bool istiRed = polje / _velicina == prazno / _velicina;
            bool istaKolona = polje % _velicina == prazno % _velicina;
            if (istiRed == istaKolona) // samo prazno polje, ili nista zajednicko
                return false;

            int korak = (istiRed ? 1 : _velicina) * (polje > prazno ? 1 : -1);
            while (prazno != polje)
            {
                Zameni(_polja, prazno, prazno + korak);
                prazno += korak;
                _brojPoteza++;
            }
            return true;
        }

        /// <summary>
        /// Slucajan raspored sa praznim poljem u donjem desnom uglu. Takav raspored
        /// moze da se slozi samo ako je broj inverzija paran; inace se zamene dve
        /// plocice, sto parnost uvek promeni.
        /// </summary>
        private static int[] Promesaj(int velicina, Random random)
        {
            int[] polja = new int[velicina * velicina];
            int brojPlocica = polja.Length - 1;
            for (int i = 0; i < brojPlocica; i++)
                polja[i] = i + 1;

            do
            {
                for (int i = brojPlocica - 1; i > 0; i--)
                    Zameni(polja, i, random.Next(i + 1));
                if (BrojInverzija(polja, brojPlocica) % 2 != 0)
                    Zameni(polja, 0, 1);
            }
            while (JeSlozena(polja));

            return polja;
        }

        private static int BrojInverzija(int[] polja, int brojPlocica)
        {
            int broj = 0;
            for (int i = 0; i < brojPlocica; i++)
            {
                for (int j = i + 1; j < brojPlocica; j++)
                {
                    if (polja[i] > polja[j])
                        broj++;
                }
            }
            return broj;
        }

        private static bool JeSlozena(int[] polja)
        {
            for (int i = 0; i < polja.Length - 1; i++)
            {
                if (polja[i] != i + 1)
                    return false;
            }
            return true;
        }

        private static void Zameni(int[] polja, int a, int b)
        {
            int privremeno = polja[a];
            polja[a] = polja[b];
            polja[b] = privremeno;
        }
    }
}
