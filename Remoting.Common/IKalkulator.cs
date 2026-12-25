namespace Remoting.Common
{
    /// <summary>
    /// Ugovor za kalkulator cija je implementacija samo na serveru
    /// (Remoting.Server, KalkulatorServis). Za poredjenje vidi klasu Kalkulator,
    /// gde je implementacija u ovom, zajednickom projektu.
    /// </summary>
    public interface IKalkulator
    {
        int Saberi(int a, int b);
        int Pomnozi(int a, int b);
    }
}
