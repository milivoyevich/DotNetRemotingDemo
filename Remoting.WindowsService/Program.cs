using System.ServiceProcess;

namespace Remoting.WindowsService
{
    static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new RemotingDemoServis());
        }
    }
}
