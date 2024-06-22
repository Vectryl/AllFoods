using System;
using System.Data.SqlClient;
using System.Data;

namespace AllFoods.HTML
{
    public partial class PersonalSpace : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["name"] == null)
                Response.Redirect("Home.aspx");

            int score = GetBestTestScore((int)Session["id"]);
            if (score == -1)
                UserBestTestScore.Text = "No Test Taken Yet";
            else
                UserBestTestScore.Text = score.ToString();

            if (!IsPostBack)
                return;

            if (Request.Form["DltAcc"] == "Delete Account")
            {
                DeletUser((int)Session["id"]);
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Home.aspx");
            }
        }

        private static int GetBestTestScore(int id)
        {
            string procedureName = "GetUserBestScore";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    object obj = command.ExecuteScalar();
                    connection.Close();
                    try
                    {
                        int score = (int)obj;
                        return score;
                    }
                    catch {
                        return -1;
                    }
                }
            }
        }

        private static void DeletUser(int id)
        {
            string procedureName = "DeleteUser";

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