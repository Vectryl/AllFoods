using System;
namespace AllFoods
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            Application["user_count"] = 0;
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            Session["authority"] = 0;
            Application["user_count"] = (int)Application["user_count"] + 1;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {
            if ((int)Application["user_count"] > 0)
                Application["user_count"] = (int)Application["user_count"] - 1;
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}