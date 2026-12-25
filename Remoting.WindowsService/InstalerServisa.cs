using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace Remoting.WindowsService
{
    /// <summary>Poziva ga InstallUtil.exe pri instalaciji i uklanjanju servisa.</summary>
    [RunInstaller(true)]
    [DesignerCategory("Code")]
    public class InstalerServisa : Installer
    {
        public InstalerServisa()
        {
            // LocalService ima najmanja prava, a za TCP port 9000 su dovoljna.
            ServiceProcessInstaller proces = new ServiceProcessInstaller();
            proces.Account = ServiceAccount.LocalService;

            ServiceInstaller servis = new ServiceInstaller();
            servis.ServiceName = RemotingDemoServis.Naziv;
            servis.DisplayName = "Remoting Demo server";
            servis.Description = "Remoting server za kalkulator, brojac i slagalicu (TCP port 9000).";
            servis.StartType = ServiceStartMode.Automatic;

            Installers.Add(proces);
            Installers.Add(servis);
        }
    }
}
