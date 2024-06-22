using System;
using System.Data.SqlClient;
using System.Data;


namespace AllFoods.HTML
{
    public partial class ChangePersonalInformation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["name"] == null)
                Response.Redirect("Home.aspx");
            if (!IsPostBack)
                return;
            string name = Request.Form["Name"];
            string email = Request.Form["Email"];
            string password = Request.Form["Password"];
            try
            {
                UpdateUserInTable((int)Session["id"], name, email, password, Session["email"].ToString());
                Session["name"] = name;
                Session["email"] = email;
                Session["password"] = password;
            }
            catch (Exception ex) { 
                Error.Text = "<div style=\"color: red;\">" + ex.Message + "</div>";
            }
        }

        private static void UpdateUserInTable(int id, string name, string email, string password, string currentEmail)
        {
            
            if (currentEmail != email && IsEmailUsed(email)) { throw new Exception("Email already in use"); }
            string procedureName = "ChangeUserInformation";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Password", password);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
        private static bool IsEmailUsed(string email)
        {
            string procedureName = "IsEmailUsed";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);
                    bool isEmailUsed = command.ExecuteScalar() != null;
                    connection.Close();
                    return isEmailUsed;
                }
            }
        }
    }
}