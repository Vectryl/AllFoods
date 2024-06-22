using AllFoods.DataTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AllFoods.HTML
{
    public partial class Users_Control : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((int)Session["authority"] < 2)
                Response.Redirect("Home.aspx");
            if (IsPostBack)
                DeletUser(int.Parse(Request.Form["ID"]));
            UsersTable.Text = GetUsersHtmlTable();
        }

        //
        // getting an html table with the users data. password excluded.
        private static string GetUsersHtmlTable()
        {
            StringBuilder htmlTable = new StringBuilder();

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                string sqlQuery = "EXEC GetAllUsers";
                SqlCommand command = new SqlCommand(sqlQuery, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                htmlTable.Append("<table border='1'>");
                htmlTable.Append("<tr><th>ID</th><th>Name</th><th>Email</th><th>Best Test Score</th><th>Authority</th></tr>");

                while (reader.Read())
                {
                    htmlTable.Append("<tr>");
                    htmlTable.Append("<td>" + reader["ID"] + "</td>");
                    htmlTable.Append("<td>" + reader["Name"] + "</td>");
                    htmlTable.Append("<td>" + reader["Email"] + "</td>");
                    htmlTable.Append("<td>" + (reader["BestTestScore"] == DBNull.Value ? "" : reader["BestTestScore"].ToString()) + "</td>");
                    htmlTable.Append("<td>" + reader["Authority"] + "</td>");
                    htmlTable.Append("</tr>");
                }
                htmlTable.Append("</table>");
            }
            return htmlTable.ToString();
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