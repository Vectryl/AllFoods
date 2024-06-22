using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;

namespace AllFoods.HTML
{
    public partial class Login : System.Web.UI.Page
    {
        static readonly string[] recognizedErrors = { "Email or password may be wrong" };
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["id"] != null)
            {
                Response.Redirect("Home.aspx");
            }
            if (!IsPostBack)
            {
                return;
            }
            try
            {
                string email = Request.Form["Email"];
                string password = Request.Form["Password"];

                if(!ValidateUser(email, password))
                {
                    throw new Exception("Email or password may be wrong");
                }
                Session["name"] = GetUsername(email);
                Session["email"] = email;
                Session["password"] = password;
                Session["authority"] = GetUserAuthority(email);
                Session["id"] = GetUserId(email);
                Response.Redirect("Home.aspx");
            }
            catch (Exception ex){ 
                if (!recognizedErrors.Contains(ex.Message)) Error.Text = "An error has occurred, Try again later";
                else Error.Text = "<div style=\"color:red;\">Error: " + ex.Message + "</div>"; 
            }
        }
        private bool ValidateUser(string email, string password)
        {
            string procedureName = "DoesUserExist";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Password", password);
                    bool doesExist = command.ExecuteScalar() != null;
                    connection.Close();
                    return doesExist;
                }
            }
        }
        private string GetUsername(string email)
        {
            string procedureName = "GetUserNameByEmail";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);
                    string name = (string)command.ExecuteScalar();
                    connection.Close();
                    return name;
                }
            }
        }
        private int GetUserAuthority(string email)
        {
            string procedureName = "GetUserAuthorityByEmail";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);
                    int authority = (int)command.ExecuteScalar();
                    connection.Close();
                    return authority;
                }
            }
        }
        private static int GetUserId(string email)
        {
            string procedureName = "GetIDByEmail";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);
                    int id = (int)command.ExecuteScalar();
                    connection.Close();
                    return id;
                }
            }
        }
    }
}