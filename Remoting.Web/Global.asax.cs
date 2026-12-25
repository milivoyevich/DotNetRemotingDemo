using System;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Web;

namespace Remoting.Web
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            ChannelServices.RegisterChannel(new TcpClientChannel(), false);
        }
    }
}
