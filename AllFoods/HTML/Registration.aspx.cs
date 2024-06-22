using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;


namespace AllFoods.HTML
{
    public partial class Registration : System.Web.UI.Page
    {
        static readonly string[] recognizedErrors = { "Email already in use"};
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
                string name = Request.Form["Name"];
                string email = Request.Form["Email"];
                string password = Request.Form["Password"];
                string confirmPassword = Request.Form["cPassword"];

                InsertUserIntoTable(name, email, password);
                Error.Text = "";
                Session["name"] = name;
                Session["email"] = email;
                Session["password"] = password;
                Session["id"] = GetUserId(email);
                Session["authority"] = 0;
                InitiateFoodTracker((int)Session["id"]);
                Response.Redirect("Home.aspx");
            }
            catch (Exception ex)
            {
                if (!recognizedErrors.Contains(ex.Message)) Error.Text = "An error has occurred, Try again later";
                else Error.Text = "<div style=\"color:red;\">Error: " + ex.Message + "</div>";
            }
        }
        private static void InsertUserIntoTable(string name, string email, string password)
        {
            if (IsEmailUsed(email)) { throw new Exception("Email already in use"); }
            string procedureName = "AddUser";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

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

        //
        // creating a row in the food tracker table for the user
        private static void InitiateFoodTracker(int id)
        {
            string procedureName = "InitiateFoodTracker";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ID", id);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
    }
}