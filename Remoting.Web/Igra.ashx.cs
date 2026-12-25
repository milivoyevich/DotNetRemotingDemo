using System;
using System.Configuration;
using System.Net.Sockets;
using System.Runtime.Remoting;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using Remoting.Common;

namespace Remoting.Web
{
    /// <summary>
    /// JSON posrednik izmedju pretrazivaca i Remoting servera.
    /// U sesiji cuva proxy ka igri; samo stanje igre je uvek na serveru.
    /// GET vraca tekucu igru; POST akcija=nova ili akcija=pomeri menja stanje.
    /// </summary>
    public class Igra : IHttpHandler, IRequiresSessionState
    {
        private const string KljucSesije = "Igra";
        private const int PocetnaVelicina = 4;

        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            try
            {
                Obradi(context);
            }
            catch (SocketException)
            {
                ServerNedostupan(context);
            }
            catch (RemotingException)
            {
                ServerNedostupan(context);
            }
        }

        private static void Obradi(HttpContext context)
        {
            IIgraSlagalice igra = (IIgraSlagalice)context.Session[KljucSesije];

            if (context.Request.HttpMethod == "GET")
            {
                PosaljiStanje(context, Pozovi(igra, i => i.VratiStanje()) ?? NovaIgra(context, PocetnaVelicina));
                return;
            }

            if (context.Request.HttpMethod != "POST")
            {
                PosaljiGresku(context, 405, "Metod nije podržan.");
                return;
            }

            switch (context.Request.Form["akcija"])
            {
                case "nova":
                    int velicina;
                    if (!int.TryParse(context.Request.Form["velicina"], out velicina)
                        || !PravilaSlagalice.JeIspravnaVelicina(velicina))
                    {
                        PosaljiGresku(context, 400, "Veličina table nije ispravna.");
                        return;
                    }
                    PosaljiStanje(context, NovaIgra(context, velicina));
                    break;

                case "pomeri":
                    int polje;
                    if (!int.TryParse(context.Request.Form["polje"], out polje))
                    {
                        PosaljiGresku(context, 400, "Potez nije ispravan.");
                        return;
                    }
                    StanjeSlagalice stanje = Pozovi(igra, i => i.Pomeri(polje));
                    if (stanje == null)
                        PosaljiGresku(context, 410, "Ova igra više ne postoji na serveru. Započni novu.");
                    else
                        PosaljiStanje(context, stanje);
                    break;

                default:
                    PosaljiGresku(context, 400, "Nepoznata akcija.");
                    break;
            }
        }

        private static StanjeSlagalice NovaIgra(HttpContext context, int velicina)
        {
            ISlagalicaServis servis = (ISlagalicaServis)Activator.GetObject(
                typeof(ISlagalicaServis), ConfigurationManager.AppSettings["SlagalicaUrl"]);
            IIgraSlagalice igra = servis.NovaIgra(velicina);
            context.Session[KljucSesije] = igra;
            return igra.VratiStanje();
        }

        /// <summary>
        /// Vraca null ako igra vise ne postoji: lease je istekao ili je server restartovan,
        /// pa proxy pokazuje na objekat koji Remoting vise ne poznaje.
        /// </summary>
        private static StanjeSlagalice Pozovi(IIgraSlagalice igra, Func<IIgraSlagalice, StanjeSlagalice> poziv)
        {
            if (igra == null)
                return null;
            try
            {
                return poziv(igra);
            }
            catch (RemotingException)
            {
                return null;
            }
        }

        private static void PosaljiStanje(HttpContext context, StanjeSlagalice stanje)
        {
            Posalji(context, new
            {
                velicina = stanje.Velicina,
                polja = stanje.Polja,
                brojPoteza = stanje.BrojPoteza,
                slozena = stanje.Slozena
            });
        }

        private static void ServerNedostupan(HttpContext context)
        {
            PosaljiGresku(context, 503, "Remoting server nije dostupan. Pokreni Remoting.Server, pa probaj ponovo.");
        }

        private static void PosaljiGresku(HttpContext context, int status, string poruka)
        {
            context.Response.StatusCode = status;
            // Bez ovoga IIS zamenjuje JSON svojom HTML stranicom greske.
            context.Response.TrySkipIisCustomErrors = true;
            Posalji(context, new { greska = poruka });
        }

        private static void Posalji(HttpContext context, object podaci)
        {
            context.Response.ContentType = "application/json";
            context.Response.Write(new JavaScriptSerializer().Serialize(podaci));
        }
    }
}
