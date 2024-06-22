using AllFoods.DataTypes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;

namespace AllFoods.HTML
{
    public partial class Test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["name"] == null)
                Response.Redirect("Home.aspx");
            if (Request.Form["LogOut"] == "Log Out")
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect("Home.aspx");
            }
            Question[] testQuestions;
            if (!IsPostBack)
            {
                testQuestions = GetTest();
                string testString = testQuestions[0].ToString(0, 0);
                int group = 1;
                int id = testQuestions[0].PossibleAnswers.Length;
                for (; group < testQuestions.Length; group++)
                {
                    testString += "<hr style=\"margin: 25px 0 15px 0; width: 95%;\" />";
                    testString += testQuestions[group].ToString(group, id);
                    id += testQuestions[group].PossibleAnswers.Length;
                }
                TestContainer.Text = testString + "<input type=\"submit\" class=\"button\" value=\"Submit Answers\" />";
                Session["test"] = testQuestions;
                return;
            }
            testQuestions = (Question[])Session["test"];
            int score = 0;
            for (int i = 0; i < testQuestions.Length; i++)
            {
                object obj = Request.Form["radio-group" + i];
                if (obj == null)
                    return;
                string answer = obj.ToString();
                if (testQuestions[i].CorrectAnswer == answer)
                    score++;
            }
            if (score == testQuestions.Length)
            {
                Message.Text = "<div style=\"position: fixed; left: 200px; top: 260px; color: white; font-size: 2em;\">A Perfect Test!!</div>";
                if ((int)Session["authority"] < 1)
                {
                    SetUserAuthority((int)Session["id"], 1);
                    Session["authority"] = 1;
                }
                SetBestTestScore((int)Session["id"], score);
                return;
            }

            if (score > GetBestTestScore((int)Session["id"]))
                SetBestTestScore((int)Session["id"], score);
            Response.Redirect("Test.aspx");
        }

        //
        // maximum amount of questions in a test
        private static readonly int MAXQUESTIONSINTEST = 5;
        //
        // an array of different questions. max - 30 questions
        private static Question[] GetTest()
        {
            int amountOfQuestions = GetAmountOfQuestions();
            int amount = Math.Min(amountOfQuestions, MAXQUESTIONSINTEST);

            Question[] res = new Question[amount];
            HashSet<int> used = new HashSet<int>();

            for (int i = 0; i < amount; i++)
            {
                Question q = GetRandomQuestion(amountOfQuestions, used);
                if (!Has(res, q))
                    res[i] = q;
                else
                    i--;
            }
            return res;
        }

        // 
        // getting a random question(question + answers) from the db
        private static Question GetRandomQuestion()
        {
            Random rnd = new Random();
            int rowIndex = rnd.Next(1, GetAmountOfQuestions() + 1);

            string procedureName = "GetQuestion";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                SqlCommand command = new SqlCommand(procedureName, connection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                command.Parameters.AddWithValue("@RowIndex", rowIndex);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string questionText = reader["Question"].ToString();
                    string correctAnswer = reader["CorrectAnswer"].ToString();
                    string wrongAnswer1 = reader["WrongAnswer1"].ToString();
                    string wrongAnswer2 = reader["WrongAnswer2"] == DBNull.Value ? null : reader["WrongAnswer2"].ToString();
                    string wrongAnswer3 = reader["WrongAnswer3"] == DBNull.Value ? null : reader["WrongAnswer3"].ToString();

                    // Create array of possible answers
                    string[] possibleAnswers;
                    if (wrongAnswer3 == null)
                    {
                        possibleAnswers = new string[] { correctAnswer, wrongAnswer1 };
                    }
                    else
                    {
                        possibleAnswers = new string[] { correctAnswer, wrongAnswer1, wrongAnswer2, wrongAnswer3 };
                    }

                    // Shuffle the possible answers (optional)
                    // possibleAnswers = possibleAnswers.OrderBy(x => Guid.NewGuid()).ToArray();

                    // Create Question object
                    return new Question(questionText, correctAnswer, possibleAnswers);
                }
            }
            return null;
        }
        // making sure to not select the same question multiple times.
        private static Question GetRandomQuestion(int amount, HashSet<int> used)
        {
            Random rnd = new Random();
            int rowIndex = rnd.Next(1, amount + 1);
            while (used.Contains(rowIndex))
            {
                rowIndex = rnd.Next(1, amount + 1);
            }
            used.Add(rowIndex);
            string procedureName = "GetQuestion";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                SqlCommand command = new SqlCommand(procedureName, connection);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@RowIndex", rowIndex);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string questionText = reader["Question"].ToString();
                    string correctAnswer = reader["CorrectAnswer"].ToString();
                    string wrongAnswer1 = reader["WrongAnswer1"].ToString();
                    string wrongAnswer2 = reader["WrongAnswer2"] == DBNull.Value ? null : reader["WrongAnswer2"].ToString();
                    string wrongAnswer3 = reader["WrongAnswer3"] == DBNull.Value ? null : reader["WrongAnswer3"].ToString();

                    // Create array of possible answers
                    string[] possibleAnswers;
                    if (wrongAnswer3 == null)
                    {
                        possibleAnswers = new string[] { correctAnswer, wrongAnswer1 };
                    }
                    else
                    {
                        possibleAnswers = new string[] { correctAnswer, wrongAnswer1, wrongAnswer2, wrongAnswer3 };
                    }

                    // Shuffle the possible answers 
                    possibleAnswers = possibleAnswers.OrderBy(x => Guid.NewGuid()).ToArray();

                    // Create Question object
                    return new Question(questionText, correctAnswer, possibleAnswers);
                }
            }
            return null;
        }

        //
        // getting the amount of individual questions stored.
        private static int GetAmountOfQuestions()
        {
            string procedureName = "GetAmountOfQuestions";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    object obj = command.ExecuteScalar();
                    connection.Close();
                    if (obj == null)
                        return 0;
                    int amount = (int)obj;
                    return amount;
                }
            }
        }

        //
        // assuming no question shares the question itself and a correct answer.
        private static bool Has(Question[] qs, Question q)
        {
            foreach (Question qq in qs)
            {
                if (qq == null)
                    return false;
                if (qq.Equals(q))
                    return true;
            }
            return false;
        }

        // 
        // gets the user's best test score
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
                    catch
                    {
                        return -1;
                    }
                }
            }
        }

        // 
        // sets the user's best test score to the new best score
        private static void SetBestTestScore(int id, int score)
        {
            string procedureName = "SetBestTestScore";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@Score", score);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }

        //
        // when a user get's a perfect test, they are upgraded to authority level 1.
        private static void SetUserAuthority(int id, int authority)
        {
            string procedureName = "ChangeUserAuthority";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    command.Parameters.AddWithValue("@Authority", authority);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
    }
}