using System;
using System.Data.SqlClient;
using System.Data;

namespace AllFoods.HTML
{
    public partial class MyFoodTracker : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null) Response.Redirect("Home.aspx");
            if (IsPostBack)
            {
                try
                {
                    if (Request.Form["addIngredient"] == "Add Ingredient")
                    {
                        AddEatenIngredient(Request.Form["Ingredient"], double.Parse(Request.Form["iAmount"]) / 100, (int)Session["id"]);
                    }
                    else if (Request.Form["addMeal"] == "Add Meal")
                    {
                        AddEatenMeal(Request.Form["Meal"], double.Parse(Request.Form["mAmount"]) / 100, (int)Session["id"]);
                    }
                    else if (Request.Form["clearIngredients"] == "Clear Ingredients")
                    {
                        string procedureName = "AddEatenIngredient";

                        using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
                        {
                            connection.Open();

                            using (SqlCommand command = new SqlCommand(procedureName, connection))
                            {
                                command.CommandType = CommandType.StoredProcedure;
                                command.Parameters.AddWithValue("@Ingredient", "");
                                command.Parameters.AddWithValue("@ID", (int)Session["id"]);
                                command.ExecuteNonQuery();
                                connection.Close();
                            }
                        }
                    }
                    else if (Request.Form["clearMeals"] == "Clear Meals")
                    {
                        string procedureName = "AddEatenMeal";

                        using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
                        {
                            connection.Open();

                            using (SqlCommand command = new SqlCommand(procedureName, connection))
                            {
                                command.CommandType = CommandType.StoredProcedure;
                                command.Parameters.AddWithValue("@Meal", "");
                                command.Parameters.AddWithValue("@ID", (int)Session["id"]);
                                command.ExecuteNonQuery();
                                connection.Close();
                            }
                        }
                    }
                    Error.Text = "";
                }
                catch (Exception ex) { Error.Text = "<div style=\"font-weight: 500; color: red;\">" + ex.Message + "</div>"; }
            }

            double totalCalories = 0;
            const int NUTRIENTTYPES = 7; // there are 7 tracked nutrients
            decimal[] totalNutrientValues = new decimal[NUTRIENTTYPES];
            string ingredientsString = "";
            try
            {
                string IngredientsData = GetEatenIngredients((int)Session["id"]);
                if (IngredientsData != "")
                {
                    ingredientsString = ExtractIngredientsData(IngredientsData, ref totalCalories, totalNutrientValues);
                    IngredientStats.Text = "<div>" + ingredientsString + "</div>";
                }
                else
                    IngredientStats.Text = "No ingredients Eaten";
            }
            catch (Exception ex)
            {
                IngredientStats.Text = ingredientsString + "\n<div style=\"color: red;\">Unable to get data</div>";
            }
            string mealsString = "";
            try
            {
                string mealsData = GetEatenMeals((int)Session["id"]);
                if (mealsData != "")
                {
                    string[] meals = mealsData.Split('+');
                    
                    foreach (string meal in meals)
                    {
                        string name = GetMealName(meal.Split('*')[1]);
                        double mul = double.Parse(meal.Split('*')[0]);
                        mealsString += "<div>" + mul * 100 + "% of the " + name + " recipe </div>";
                        string IngredientsData = GetMealIngredients(name);
                        ExtractIngredientsData(IngredientsData, ref totalCalories, totalNutrientValues, mul);
                    }
                    MealStats.Text = "<div>" + mealsString + "</div>";
                }
                else
                    MealStats.Text = "No meals Eaten";
            }
            catch (Exception ex)
            {
                MealStats.Text = mealsString + "\n<div style=\"color: red;\">Unable to get data</div>";
            }
            NutrientStats.Text = "<div> Calories - " + Math.Round(totalCalories) + " </div>" + ArrToDisplayString(totalNutrientValues);
            IngredientsTable.Text = FoodDataControl.GetAllIngredientsAsHtmlTable();
            MealsTable.Text = FoodDataControl.GetAllMealsAsHtmlTable();
        }

        //
        // Adding new data into the user's food tracker
        private static void AddEatenIngredient(string ingredient, double amount, int id)
        {
            var ingredientID = ValidateIngredient(ingredient);
            if (ingredientID == null) { throw new Exception("Unknown ingredient"); }

            ingredient = ingredientID.ToString();

            string ingredients = GetEatenIngredients(id);
            if (ingredients == "")
            {
                ingredients = amount + "*" + ingredient;
            }
            else
            {
                ingredients += ("+" + amount + "*" + ingredient);
            }
            if (ingredients.Length > 200) { throw new Exception("You have reached the maximum amount of ingredients"); }

            string procedureName = "AddEatenIngredient";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Ingredient", ingredients);
                    command.Parameters.AddWithValue("@ID", id);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }
        private static void AddEatenMeal(string meal, double amount, int id)
        {
            var mealID = ValidateMeal(meal);
            if (mealID == null) { throw new Exception("Unknown Meal, one of the ingredients may have been removed"); }

            meal = mealID.ToString();

            string meals = GetEatenMeals(id);
            if (meals == "")
            {
                meals = amount + "*" + meal;
            }
            else
            {
                meals += ("+" + amount + "*" + meal);
            }
            if (meals.Length > 200) { throw new Exception("You have reached the maximum amount of Meals"); }

            string procedureName = "AddEatenMeal";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Meal", meals);
                    command.Parameters.AddWithValue("@ID", id);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
        }

        //
        // getting the eaten food from the users food tracker
        private static string GetEatenIngredients(int id)
        {
            string procedureName = "GetIngredientsEaten";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    var ingredientseaten = command.ExecuteScalar();
                    if (ingredientseaten == null)
                        return null;
                    connection.Close();
                    return ingredientseaten.ToString();
                }
            }
        }
        private static string GetEatenMeals(int id)
        {
            string procedureName = "GetMealsEaten";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    var mealsEaten = command.ExecuteScalar();
                    if (mealsEaten == null)
                        return null;
                    connection.Close();
                    return mealsEaten.ToString();
                }
            }
        }

        //
        // validating if input ingredient/meal are saved in the db
        private static object ValidateIngredient(string ingredient)
        {
            string procedureName = "DoesIngredientExist";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", ingredient);
                    object obj = command.ExecuteScalar();
                    connection.Close();
                    return obj;

                }
            }
        }
        private static object ValidateMeal(string meal)
        {
            string procedureName = "DoesMealExist";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", meal);
                    object obj = command.ExecuteScalar();
                    connection.Close();
                    return obj;
                }
            }
        }

        //
        // getting ingredient data
        private static int GetIngredientCalories(int id)
        {
            string procedureName = "GetCaloriesByIngredientID";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    object obj = command.ExecuteScalar();
                    if (obj != null)
                    {
                        int calories = (int)command.ExecuteScalar();
                        connection.Close();
                        return calories;
                    }
                    connection.Close();
                    return 0;
                }
            }
        }
        private static string GetIngredientName(int id)
        {
            string procedureName = "GetNameByIngredientID";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", id);
                    object obj = command.ExecuteScalar();
                    if (obj != null)
                    {
                        string name = obj.ToString();
                        connection.Close();
                        return name;
                    }
                    return null;
                }
            }
        }

        //
        // getting meal data
        private static string GetMealIngredients(string meal)
        {
            string procedureName = "GetMealsIngredients";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", meal);
                    string ingredients = command.ExecuteScalar().ToString();
                    connection.Close();
                    return ingredients;
                }
            }
        }
        private static string GetMealName(string meal)
        {
            string procedureName = "GetMealName";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", int.Parse(meal));
                    string name = command.ExecuteScalar().ToString();
                    connection.Close();
                    return name;
                }
            }
        }

        // 
        // displaying stats about the tracked food
        private static readonly string[] columnNames = { "TotalFat", "Cholesterol", "Sodium", "TotalCarbohydrate", "DietaryFiber", "TotalSugars", "Protein" };
        private static string ArrToDisplayString(decimal[] arr)
        {
            string displayString = "";
            for (int i = 0; i < columnNames.Length; i++)
            {
                displayString += "<div>" + columnNames[i] + " - " + arr[i] + "</div>";
            }
            return displayString;
        }
        
        //
        // extracting data from the ingredients/meals, everything tracked is passed by reference.
        private static void ExtractIngredientNutrients(string name, decimal[] nutrientValues, double mul = 1)
        {
            if (name == null) return;
            string procedureName = "GetIngredientNutrients";

            using (SqlConnection connection = new SqlConnection(ConString.CONSTRING))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", name);

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader == null) return;
                    if (reader.Read())
                    {
                        for (int i = 0; i < nutrientValues.Length; i++)
                        {
                            nutrientValues[i] += reader.GetDecimal(reader.GetOrdinal(columnNames[i])) * (decimal)mul;
                        }
                    }
                }
            }
        }
        // this function v calls this function ^
        private static string ExtractIngredientsData(string ingredientsData, ref double calories, decimal[] nutrientValues, double mul = 1)
        {
            double mulSave = mul;
            string[] ingredients = ingredientsData.Split('+');
            string ingredientsString = "";
            foreach (string ingredient in ingredients)
            {
                int id = int.Parse(ingredient.Split('*')[1]);
                double amount = double.Parse(ingredient.Split('*')[0]) * 100;
                mul *= amount / 100;
                string name = GetIngredientName(id);
                ingredientsString += "<div>" + amount + " grams of " + name + "</div>";
                calories += GetIngredientCalories(id) * (double)mul;
                ExtractIngredientNutrients(name, nutrientValues, 1);
                mul = mulSave;
            }
            return ingredientsString;
        }
    }
}