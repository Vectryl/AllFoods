using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using AllFoods.DataTypes;
using System.Text;

namespace AllFoods.HTML
{
    public partial class FoodDataControl : System.Web.UI.Page
    {
        //
        // calls the nessecary functions given the desired operation
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((int)Session["authority"] < 1)
            {
                Response.Redirect("Home.aspx");
            }

            if (IsPostBack)
            {
                try
                {
                    string url = Request.Form["url"];
                    if (url != null && url != "")
                        AddData(url);
                    else
                    {
                        if (Request.Form["RmvIng"] == "Remove Ingredient")
                        {
                            int id = int.Parse(Request.Form["iID"]);
                            RemoveIngredient(id);
                        }
                        else if (Request.Form["RmvMeal"] == "Remove Meal")
                        {
                            int id = int.Parse(Request.Form["mID"]);
                            RemoveMeal(id);
                        }
                    }
                    Error.Text = "";
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("Violation of UNIQUE KEY constraint"))
                    {
                        Error.Text = "<div style=\"display: flex; justify-content: center; margin: 10px 0 0 0; width: 100%; color: red;\">Meal Alreay Exists</div>";
                        return;
                    }
                    if (ex.Message.Contains("Object"))
                    {
                        Error.Text = "<div style=\"display: flex; justify-content: center; margin: 10px 0 0 0; width: 100%; color: red;\">An Error Has Occurd</div>";
                        return;
                    }
                    Error.Text = "<div style=\"display: flex; justify-content: center; margin: 10px 0 0 0; width: 100%; color: red;\">" + ex.Message + "</div>";
                }
            }
            string ingredients = GetAllIngredientsAsHtmlTable();
            IngredientsTable.Text = ingredients;
            string meals = GetAllMealsAsHtmlTable();
            MealsTable.Text = meals;
        }

        //
        // given the url it decides wheter it's an ingredient or a meal
        private static void AddData(string url)
        {
            if (url.Contains("https://www.fatsecret.com/calories-nutrition"))
            {
                Ingredient ingredient = FetchIngredientFromFatSecret(url);
                InsertIngredientIntoTable(ingredient);
            }
            else if (url.Contains("https://www.fatsecret.com/recipes/"))
            {
                Meal meal = FetchMealFromFatSecret(url);
                InsertMealIntoTable(meal);
            }
            else
            {
                throw new Exception("url doesn't match format");
            }
        }

        //
        // inserting the data into the table
        private static void InsertIngredientIntoTable(Ingredient ingredient)
        {
            string procedureName = "AddIngredient";
            string name = ingredient.Name;
            int calories = ingredient.Calories;
            decimal[] nutrient_values = Array.ConvertAll(ingredient.NutrientValues, item => (decimal)item);

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 70) { Value = name });
                    command.Parameters.Add(new SqlParameter("@Calories100g", SqlDbType.Int) { Value = calories });

                    string[] parameter_names =
                        { "@TotalFat", "@Cholesterol", "@Sodium", "@TotalCarbohydrate", "@DietaryFiber", "@TotalSugars", "@Protein" };

                    SqlDbType[] parameter_types =
                        { SqlDbType.Decimal, SqlDbType.Decimal, SqlDbType.Decimal, SqlDbType.Decimal, SqlDbType.Decimal, SqlDbType.Decimal, SqlDbType.Decimal };

                    byte[] precision = { 5, 6, 7, 5, 5, 5, 5 };
                    byte[] scale = { 2, 2, 2, 2, 2, 2, 2 };

                    for (int i = 0; i < nutrient_values.Length; i++)
                    {
                        command.Parameters.Add(new SqlParameter(parameter_names[i], parameter_types[i])
                        {
                            Precision = precision[i],
                            Scale = scale[i],
                            Value = nutrient_values[i]
                        });
                    }
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
        private static void InsertMealIntoTable(Meal meal)
        {
            string procedureName = "AddMeal";
            string name = meal.Name;
            string ingredients = meal.ingredients;
            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@ingredients", ingredients);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }

        //
        // Fetching the data from fat-secret and returning a costum object containing the data
        private static Ingredient FetchIngredientFromFatSecret(string url)
        {
            if (!url.Contains("portionamount=100.000"))
                FetchUnformattedIngredientFromFatSecret(url);

            var document = FetchDocument(url);

            // if the listing is archived it means that some data might be missing,
            // Taking the data will hurt the functionality of the code and produce incorrect reulsts.
            if (document.Text.Contains("This listing is archived because the product or food is outdated or no longer available"))
                throw new Exception("Ingredient is outdated");

            string name = FetchName(document);
            int calories = FetchCalories(document);

            var nutrientXPaths = new Dictionary<string, string>
            {
                { "Total Fat", "//div[@class='nutrient black left'][text()='Total Fat']/following-sibling::div[@class='nutrient value left']" },
                { "Cholesterol", "//div[@class='nutrient black left'][text()='Cholesterol']/following-sibling::div[@class='nutrient value left']" },
                { "Sodium", "//div[@class='nutrient black left'][text()='Sodium']/following-sibling::div[@class='nutrient value left']" },
                { "Total Carbohydrates", "//div[@class='nutrient black left'][text()='Total Carbohydrate']/following-sibling::div[@class='nutrient value left']" },
                { "Dietary Fiber", "//div[@class='nutrient sub left'][text()='Dietary Fiber']/following-sibling::div[@class='nutrient value left']" },
                { "Total Sugars", "//div[@class='nutrient sub left'][text()='Sugars']/following-sibling::div[@class='nutrient value left']" },
                { "Protein", "//div[@class='nutrient black left'][text()='Protein']/following-sibling::div[@class='nutrient value left']" }
            };
            double[] nutrientValues = new double[nutrientXPaths.Count];
            int index = -1;
            foreach (var kvp in nutrientXPaths)
            {
                index++;
                var nutrientValueElement = document.DocumentNode.SelectSingleNode(kvp.Value);

                if (nutrientValueElement == null)
                {
                    Console.WriteLine($"No value found for {kvp.Key}");
                    nutrientValues[index] = -1;
                    continue;
                }
                if (double.TryParse(ConvertMeasurementToTableFormat(nutrientValueElement.InnerText), out double value))
                    nutrientValues[index] = value;
                else
                {
                    Console.WriteLine($"Error parsing value for {kvp.Key}");
                    nutrientValues[index] = 0;
                }
            }

            return new Ingredient(name, calories, nutrientValues);
        }
        private static Ingredient FetchUnformattedIngredientFromFatSecret(string url)
        {
            var document = FetchDocument(url);
            if (document.Text.Contains("This listing is archived because the product or food is outdated or no longer available"))
                throw new Exception("Ingredient is outdated");

            string formattedUrl = FetchFormattedIngredientUrl(url);
            if (formattedUrl != "https://www.fatsecret.com/")
                return FetchIngredientFromFatSecret(formattedUrl);

            double ratio = 100 / FetchPortion(document);

            string name = FetchName(document);
            int calories = (int)Math.Round((double)FetchCalories(document) * ratio);

            var nutrientXPaths = new Dictionary<string, string>
            {
                { "Total Fat", "//div[@class='nutrient black left'][text()='Total Fat']/following-sibling::div[@class='nutrient value left']" },
                { "Cholesterol", "//div[@class='nutrient black left'][text()='Cholesterol']/following-sibling::div[@class='nutrient value left']" },
                { "Sodium", "//div[@class='nutrient black left'][text()='Sodium']/following-sibling::div[@class='nutrient value left']" },
                { "Total Carbohydrates", "//div[@class='nutrient black left'][text()='Total Carbohydrate']/following-sibling::div[@class='nutrient value left']" },
                { "Dietary Fiber", "//div[@class='nutrient sub left'][text()='Dietary Fiber']/following-sibling::div[@class='nutrient value left']" },
                { "Total Sugars", "//div[@class='nutrient sub left'][text()='Sugars']/following-sibling::div[@class='nutrient value left']" },
                { "Protein", "//div[@class='nutrient black left'][text()='Protein']/following-sibling::div[@class='nutrient value left']" }
            };
            double[] nutrientValues = new double[nutrientXPaths.Count];
            int index = -1;
            foreach (var kvp in nutrientXPaths)
            {
                index++;
                var nutrientValueElement = document.DocumentNode.SelectSingleNode(kvp.Value);

                if (nutrientValueElement == null)
                {
                    Console.WriteLine($"No value found for {kvp.Key}");
                    nutrientValues[index] = -1;
                    continue;
                }
                if (double.TryParse(ConvertMeasurementToTableFormat(nutrientValueElement.InnerText), out double value))
                    nutrientValues[index] = value * ratio;
                else
                {
                    Console.WriteLine($"Error parsing value for {kvp.Key}");
                    nutrientValues[index] = 0;
                }
            }
            return new Ingredient(name, calories, nutrientValues);
        }
        private static Meal FetchMealFromFatSecret(string url)
        {
            var document = FetchDocument(url);
            string name = FetchName(document);

            Dictionary<string, string> ingredientDict = new Dictionary<string, string>();

            // Select all <a> elements with class="ingredient"
            var ingredientNodes = document.DocumentNode.SelectNodes("//ul[@class='plain ingredients']/li[@class='ingredient']/a");

            if (ingredientNodes != null)
            {
                foreach (var node in ingredientNodes)
                {
                    string iName = node.GetAttributeValue("title", "");
                    string iUrl = "https://www.fatsecret.com" + node.GetAttributeValue("href", "");

                    if (!IsIngredientSaved(iName))
                    {
                        Ingredient ingredient;
                        string newUrl = FetchFormattedIngredientUrl(iUrl);
                        if (newUrl == "https://www.fatsecret.com/")
                            ingredient = FetchUnformattedIngredientFromFatSecret(iUrl);
                        else
                            ingredient = FetchIngredientFromFatSecret(newUrl);
                        InsertIngredientIntoTable(ingredient);
                    }

                    ingredientDict[iName.Trim()] = iUrl;
                }
                String ingredients = "";
                foreach (KeyValuePair<string, string> kvp in ingredientDict)
                {
                    if (ingredients.Length == 0)
                    {
                        ingredients += Math.Round(GetRatio(kvp.Value, kvp.Key), 2) + "*" + GetIngredientID(kvp.Key);
                    }
                    else
                    {
                        string appending = "+" + Math.Round(GetRatio(kvp.Value, kvp.Key), 2) + "*" + GetIngredientID(kvp.Key);
                        ingredients += appending;
                    }
                }
                return new Meal(name, ingredients);
            }
            else
                throw new Exception("failed to fetch ingredients");
        }

        //
        // fetching the url to the 100g portion of the ingredient
        private static string FetchFormattedIngredientUrl(string url)
        {
            string link = null;
            var document = FetchDocument(url);
            HtmlNode linkNode = document.DocumentNode.SelectSingleNode("//a[text()='100 g']");
            if (linkNode != null)
            {
                link = linkNode.GetAttributeValue("href", "");

            }
            return "https://www.fatsecret.com/" + link;
        }     //
        private static HtmlDocument FetchDocument(string url)
        {
            var document = new HtmlWeb().Load(url);
            if (document == null) { throw new Exception("page not found"); }
            return document;
        }             //
        private static string FetchName(HtmlDocument document)
        {
            HtmlNode node = document.DocumentNode.SelectSingleNode("//div[@class='breadcrumb_noLink']");
            return node == null ? throw new Exception("Unable to fetch name") : node.InnerText.Trim();
        }            //
        private static int FetchCalories(HtmlDocument document)
        {
            return int.Parse(document.DocumentNode.SelectSingleNode("//div[@class='hero_value black right']").InnerText.Trim());
        }           //
        private static string ConvertMeasurementToTableFormat(string val)
        {
            if (val.Length == 0) return val;
            if (val[val.Length - 1] < '0' || val[val.Length - 1] > '9')
                return ConvertMeasurementToTableFormat(val.Substring(0, val.Length - 1));
            return val;
        } //
        private static double FetchPortion(HtmlDocument document)
        {
            var servingSizeNode = document.DocumentNode.SelectSingleNode("//td[@class='serving_size black us serving_size_value']");

            if (servingSizeNode != null)
            {
                var servingSizeText = servingSizeNode.InnerText;
                var startIndex = servingSizeText.IndexOf('(') + 1;
                var endIndex = servingSizeText.IndexOf('g'); try
                {
                    if (startIndex > 0 && endIndex > startIndex)
                    {
                        var weightText = servingSizeText.Substring(startIndex, endIndex - startIndex).Trim();

                        return double.Parse(weightText);
                    }
                    endIndex = servingSizeText.IndexOf('m');
                    if (startIndex > 0 && endIndex > startIndex)
                    {
                        var weightText = servingSizeText.Substring(startIndex, endIndex - startIndex).Trim();
                        return double.Parse(weightText);
                    }
                }
                catch
                {
                    throw new Exception("ingredient doesn't have a portion description");
                }
            }
            throw new Exception("Unable to fetch unformatted ingredient");
        }         //
        private static int FetchSodium(HtmlDocument document)
        {
            HtmlNode sodiumNode = document.DocumentNode.SelectSingleNode("//div[@class='nutrient black left' and text()='Sodium']");

            if (sodiumNode != null)
            {
                // Get the following sibling div element containing Sodium value
                HtmlNode sodiumValueNode = sodiumNode.SelectSingleNode("following-sibling::div[@class='nutrient value left']");

                // Extract the sodium value
                string sodiumValue = sodiumValueNode.InnerText;

                return int.Parse(ConvertMeasurementToTableFormat(sodiumValue));
            }
            throw new Exception("Unable to fetch sodium");
        }             //
        private static double FetchCarbs(HtmlDocument document)
        {
            HtmlNode carbsNode = document.DocumentNode.SelectSingleNode("//div[@class='nutrient black left' and text()='Total Carbohydrate']");

            if (carbsNode != null)
            {
                HtmlNode carbsValueNode = carbsNode.SelectSingleNode("following-sibling::div[@class='nutrient value left']");

                string carbsValue = carbsValueNode.InnerText;

                return double.Parse(ConvertMeasurementToTableFormat(carbsValue));
            }
            throw new Exception("Unable to fetch Carbohydrates");
        }           //

        //
        // getting data from the table
        private static bool IsIngredientSaved(string name)
        {
            string procedureName = "DoesIngredientExist";
            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);
                    return command.ExecuteScalar() != null;
                }
            }
        }    //
        private static int GetIngredientCalories(string name)
        {
            string procedureName = "GetCaloriesByIngredientName";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);
                    object obj = command.ExecuteScalar();
                    if (obj == null)
                        throw new Exception("One of the ingredients name may be over 70 characters");
                    int calories = (int)obj;
                    connection.Close();
                    return calories;
                }
            }
        } //
        private static int GetIngredientSodium(string name)
        {
            string procedureName = "GetSodiumByIngredientName";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);
                    int sodium = (int)command.ExecuteScalar();
                    connection.Close();
                    return sodium;
                }
            }
        }   //
        private static int GetIngredientCarbs(string name)
        {
            string procedureName = "GetCarbsByIngredientName";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);
                    double res = double.Parse(command.ExecuteScalar().ToString());
                    int carbs = (int)res;
                    connection.Close();
                    return carbs;
                }
            }
        }    //
        private static int GetIngredientID(string name)
        {
            string procedureName = "GetIngredientIdByName";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);
                    int id = (int)command.ExecuteScalar();
                    connection.Close();
                    return id;
                }
            }
        }       //

        //
        // Ratio Between Portion in meal to 100g portion
        private static double GetRatio(string x, string y)
        {
            double yVal = GetIngredientCalories(y);
            if (yVal == 0) { return GetRatioBySodium(x, y); }
            return FetchCalories(FetchDocument(x)) / yVal;
        }          //
        private static double GetRatioBySodium(string x, string y)
        {
            int ySodium = GetIngredientSodium(y);
            if (ySodium == 0) { return GetRatioByCarbs(x, y); }
            int xSodium = FetchSodium(FetchDocument(x));
            return xSodium / ySodium;
        }  //
        private static double GetRatioByCarbs(string x, string y)
        {
            int ySodium = GetIngredientCarbs(y);
            if (ySodium == 0) { throw new Exception("unable to get the ratio of the ingredient"); }
            double xSodium = FetchCarbs(FetchDocument(x));
            return xSodium / ySodium;
        }   //

        private static void RemoveIngredient(int id)
        {
            string procedureName = "RemoveIngredient";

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
        private static void RemoveMeal(int id)
        {
            string procedureName = "RemoveMeal";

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

        //
        // getting an html table of all the ingredients
        public static string GetAllIngredientsAsHtmlTable()
        {
            StringBuilder htmlTable = new StringBuilder();

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                string sqlQuery = "EXEC GetAllIngredients;";
                SqlCommand command = new SqlCommand(sqlQuery, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                htmlTable.Append("<div style='max-height: 400px; overflow-y: auto;'>");
                htmlTable.Append("<table border='1' style='width: 100%; border-collapse: collapse;'>");
                htmlTable.Append("<tr><th>ID</th><th>Name</th><th>Calories/100g</th><th>Total Fat(g)</th><th>Cholesterol(mg)</th><th>Sodium(mg)</th><th>Total Carbohydrate(g)</th><th>Dietary Fiber(g)</th><th>Total Sugars(g)</th><th>Protein(g)</th></tr>");

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        htmlTable.Append("<tr>");
                        htmlTable.Append("<td>" + reader["ID"] + "</td>");
                        htmlTable.Append("<td>" + reader["Name"] + "</td>");
                        htmlTable.Append("<td>" + reader["Calories100g"] + "</td>");
                        htmlTable.Append("<td>" + reader["TotalFat"] + "</td>");
                        htmlTable.Append("<td>" + reader["Cholesterol"] + "</td>");
                        htmlTable.Append("<td>" + reader["Sodium"] + "</td>");
                        htmlTable.Append("<td>" + reader["TotalCarbohydrate"] + "</td>");
                        htmlTable.Append("<td>" + reader["DietaryFiber"] + "</td>");
                        htmlTable.Append("<td>" + reader["TotalSugars"] + "</td>");
                        htmlTable.Append("<td>" + reader["Protein"] + "</td>");
                        htmlTable.Append("</tr>");
                    }
                }
                htmlTable.Append("</table>");
                htmlTable.Append("</div>");
            }
            return htmlTable.ToString();
        }

        //
        // getting an html table of all the meals
        public static string GetAllMealsAsHtmlTable()
        {
            StringBuilder htmlTable = new StringBuilder();

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                string sqlQuery = "EXEC GetAllMeals;";
                SqlCommand command = new SqlCommand(sqlQuery, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                htmlTable.Append("<div class='scrollable-table-wrapper'>");
                htmlTable.Append("<table border='1' style='width: 100%; border-collapse: collapse; color'>");
                htmlTable.Append("<tr><th>ID</th><th>Name</th><th>Ingredients</th></tr>");

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        htmlTable.Append("<tr>");
                        htmlTable.Append("<td>" + reader["ID"] + "</td>");
                        htmlTable.Append("<td>" + reader["Name"] + "</td>");
                        htmlTable.Append("<td>" + reader["Ingredients"] + "</td>");
                        htmlTable.Append("</tr>");
                    }
                }
                htmlTable.Append("</table>");
                htmlTable.Append("</div>");
            }
            return htmlTable.ToString();
        }
    }
}