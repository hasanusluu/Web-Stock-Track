using System.Web;
using System.Web.SessionState;

namespace WEB_Proje
{
    public class Logout : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Session.Clear();
            context.Session.Abandon();
            context.Response.Redirect("Login.aspx", false);
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
