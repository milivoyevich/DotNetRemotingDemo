using System;

namespace Remoting.Common
{
    /// <summary>
    /// Fabrika igara, dostupna na poznatoj adresi (well-known objekat).
    /// </summary>
    public interface ISlagalicaServis
    {
        /// <summary>
        /// Pravi igru na serveru. Klijent dobija proxy ka njoj, a ne kopiju.
        /// </summary>
        /// <param name="velicina">Broj polja po strani, od MinVelicina do MaxVelicina.</param>
        IIgraSlagalice NovaIgra(int velicina);
    }

    /// <summary>
    /// Jedna igra. Zivi na serveru i prenosi se po referenci (MarshalByRefObject).
    /// </summary>
    public interface IIgraSlagalice
    {
        StanjeSlagalice VratiStanje();

        /// <summary>
        /// Pomera plocicu sa datog polja ka praznom polju, zajedno sa svim plocicama
        /// izmedju njih. Potez koji nije dozvoljen ne menja stanje.
        /// </summary>
        StanjeSlagalice Pomeri(int polje);
    }

    public static class PravilaSlagalice
    {
        public const int MinVelicina = 3;
        public const int MaxVelicina = 10;

        public static bool JeIspravnaVelicina(int velicina)
        {
            return velicina >= MinVelicina && velicina <= MaxVelicina;
        }
    }

    /// <summary>
    /// Snimak stanja igre. Prenosi se po vrednosti (Serializable).
    /// </summary>
    [Serializable]
    public class StanjeSlagalice
    {
        public int Velicina { get; set; }

        /// <summary>Brojevi po redovima, sleva nadesno; 0 je prazno polje.</summary>
        public int[] Polja { get; set; }

        public int BrojPoteza { get; set; }
        public bool Slozena { get; set; }
    }
}
