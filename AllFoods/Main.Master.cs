using System;

namespace AllFoods
{
    public partial class Main : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Form["LogOut"] == "Log Out")
            {
                Session.Clear();
                Response.Redirect("Home.aspx");
            }
            if (Session["name"] == null)
            {
                LeftHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"Visitor.aspx\" class=\"Head_Link\">Visitor</a>" + 
                    "</Head_Link_Container>";
                RightHeadLinks.Text = "<Head_Link_Container style=\"margin: 0 20px 0 0;\">" +
                    "<a href=\"Registration.aspx\" class=\"Head_Link\">Registration</a>\r\n" +
                    "<a href=\"Login.aspx\" class=\"Head_Link\">Login</a>" +
                    "</Head_Link_Container>";
            }
            else if ((int)Session["authority"] == 0)
            {
                LeftHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"PersonalSpace.aspx\" class=\"Head_Link\">"+ Session["name"].ToString() +"</a>" +
                    "<a href=\"MyFoodTracker.aspx\" class=\"Head_Link\">Food Tracker</a>" +
                     "<a href=\"Test.aspx\" class=\"Head_Link\">Take A Test</a>" +
                    "</Head_Link_Container>";
                RightHeadLinks.Text = "<Head_Link_Container>" +
                    "<div style=\"height: 100%;\">" + "<input type=\"submit\" class=\"log_out\" name=\"LogOut\" value=\"Log Out\" />" + "</div>" +
                    "</Head_Link_Container>";
            }
            else if ((int)Session["authority"] == 1)
            {
                LeftHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"PersonalSpace.aspx\" class=\"Head_Link\">" + Session["name"].ToString() + "</a>" +
                    "<a href=\"MyFoodTracker.aspx\" class=\"Head_Link\">Food Tracker</a>" +
                    "<a href=\"Test.aspx\" class=\"Head_Link\">Take A Test</a>" +
                    "</Head_Link_Container>";
                RightHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"FoodDataControl.aspx\" class=\"Head_Link\">Food Data Control</a>" +
                    "<div style=\"height: 100%;\">" + "<input type=\"submit\" class=\"log_out\" name=\"LogOut\" value=\"Log Out\" />" + "</div>" +
                    "</Head_Link_Container>";
            }
            else if ((int)Session["authority"] == 2)
            {
                LeftHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"PersonalSpace.aspx\" class=\"Head_Link\">" + Session["name"].ToString() + "</a>" +
                    "<a href=\"MyFoodTracker.aspx\" class=\"Head_Link\">Food Tracker</a>" +
                    "<a href=\"Test.aspx\" class=\"Head_Link\">Take A Test</a>" +
                    "</Head_Link_Container>";
                RightHeadLinks.Text = "<Head_Link_Container>" +
                    "<a href=\"FoodDataControl.aspx\" class=\"Head_Link\">Food Data Control</a>" +
                    "<a href=\"TestManagement.aspx\" class=\"Head_Link\">Test Management</a>" +
                    "<a href=\"UsersControl.aspx\" class=\"Head_Link\">Users Control</a>" +
                    "<div style=\"height: 100%;\">" + "<input type=\"submit\" class=\"log_out\" name=\"LogOut\" value=\"Log Out\" />" + "</div>" +
                    "</Head_Link_Container>";
            }
        }
    }
}