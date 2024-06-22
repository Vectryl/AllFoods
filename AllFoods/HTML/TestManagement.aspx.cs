using System;
using System.Data.SqlClient;
using System.Data;

using System.Text;

namespace AllFoods.HTML
{
    public partial class TestManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((int)Session["authority"] < 2) Response.Redirect("Home.aspx");
            if (IsPostBack)
            {
                try
                {
                    if (Request.Form["AddBooleanQuestion"] == "Add Question")
                    {
                        AddQuestion(Request.Form["bQuestion"].ToString(), Request.Form["bCorrectAnswer"].ToString(), Request.Form["bWrongAnswer"].ToString());
                    }
                    else if (Request.Form["AddQuestion"] == "Add Question")
                    {
                        AddQuestion(Request.Form["Question"].ToString(), Request.Form["CorrectAnswer"].ToString(), Request.Form["WrongAnswer1"].ToString(), Request.Form["WrongAnswer2"].ToString(), Request.Form["WrongAnswer3"].ToString());
                    }
                    else if (Request.Form["DltQ"] == "Delete Question")
                    {
                        DeleteQuestion(Request.Form["dQuestion"]);
                    }
                }
                catch (Exception ex)
                {
                    Error.Text = "<div style=\"margin: 20px 0 0 0; width: 350px; color: red;\">" + ex.Message + "</div>";
                }
            }
            QuestionsTable.Text = GetAllQuestionsAsHtmlTable();
        }

        // adding a question based on the data 4choice/boolean
        private static void AddQuestion(string question, string correctAnswer, string wrongAnswer)
        {
            string procedureName = "AddBooleanQuestion";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Question", question);
                    command.Parameters.AddWithValue("@CorrectAnswer", correctAnswer);
                    command.Parameters.AddWithValue("@WrongAnswer", wrongAnswer);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
        private static void AddQuestion(string question, string correctAnswer, string wrongAnswer1, string wrongAnswer2, string wrongAnswer3)
        {
            string procedureName = "AddQuestion";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Question", question);
                    command.Parameters.AddWithValue("@CorrectAnswer", correctAnswer);
                    command.Parameters.AddWithValue("@WrongAnswer1", wrongAnswer1);
                    command.Parameters.AddWithValue("@WrongAnswer2", wrongAnswer2);
                    command.Parameters.AddWithValue("@WrongAnswer3", wrongAnswer3);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }

        private static void DeleteQuestion(string question)
        {
            string procedureName = "DeleteQuestion";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Question", question);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }

        // getting all questions as an html table
        private static string GetAllQuestionsAsHtmlTable()
        {
            StringBuilder htmlTable = new StringBuilder();

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                string sqlQuery = "EXEC GetAllQuestions";
                SqlCommand command = new SqlCommand(sqlQuery, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                htmlTable.Append("<div style='max-height: 400px; overflow-y: auto;'>");
                htmlTable.Append("<table border='1' style='width: 100%; border-collapse: collapse;'>");
                htmlTable.Append("<tr><th>Question</th><th>Correct Answer</th><th>Wrong Answer1</th><th>Wrong Answer2</th><th>Wrong Answer3</th></tr>");

                while (reader.Read())
                {
                    htmlTable.Append("<tr>");
                    htmlTable.Append("<td>" + reader["Question"] + "</td>");
                    htmlTable.Append("<td>" + reader["CorrectAnswer"] + "</td>");
                    htmlTable.Append("<td>" + reader["WrongAnswer1"] + "</td>");
                    htmlTable.Append("<td>" + (reader["WrongAnswer2"] == DBNull.Value ? "" : reader["WrongAnswer2"].ToString()) + "</td>");
                    htmlTable.Append("<td>" + (reader["WrongAnswer3"] == DBNull.Value ? "" : reader["WrongAnswer3"].ToString()) + "</td>");
                    htmlTable.Append("</tr>");
                }
                htmlTable.Append("</table>");
                htmlTable.Append("</div>");
            }
            return htmlTable.ToString();
        }
    }
}