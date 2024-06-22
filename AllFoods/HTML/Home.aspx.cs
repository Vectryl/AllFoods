using System;

namespace AllFoods.HTML
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["name"] == null)
            {
                HomeContent.Text = "<div style=\"margin: 20px; text-align: center; color: white; font-size: 1.4em; font-weight: 600;\">" +
                    "Always wanted to lose weight?" +
                    "<br />Maybe even gain muscle?<br /> Whatever your dietary needs are," +
                    "I Built This For You.<br />" +
                    "<a href=\"Registration.aspx\" style=\"color: white; text-decoration:none;\">Sign Up Now!</a>" +
                    "</div>";
            }
            else
            {
                HomeContent.Text = "<div style=\"margin: 20px; text-align: center; color: white; font-size: 1.4em; font-weight: 600;\">" +
                    "Where have you been?" +
                    "<br />" +
                    "The calories aren't going to start tracking themselves." +
                    "<br />" +
                    "<a href=\"Test.aspx\" style=\"color: white; text-decoration:none;\">Test Your Knowledge!</a>" +
                    "</div>";
            }
        }
    }
}