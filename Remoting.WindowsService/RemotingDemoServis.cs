using System.ServiceProcess;
using Remoting.Server;

namespace Remoting.WindowsService
{
    /// <summary>
    /// Windows servis kao domacin istog Remoting servera koji pokrece i konzola.
    /// Kanal i registracije su u klasi RemotingHost.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class RemotingDemoServis : ServiceBase
    {
        public const string Naziv = "RemotingDemo";

        public RemotingDemoServis()
        {
            ServiceName = Naziv;
        }

        // Ako port nije slobodan, izuzetak odavde zaustavlja servis,
        // a ServiceBase ga upisuje u Event Log (Application).
        protected override void OnStart(string[] args)
        {
            RemotingHost.Pokreni();
        }

        // OnStop nije potreban: posle zaustavljanja proces se gasi, a sa njim i kanal.
    }
}
