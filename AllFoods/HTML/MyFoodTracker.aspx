<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="MyFoodTracker.aspx.cs" Inherits="AllFoods.HTML.MyFoodTracker" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Extra.css" rel="stylesheet" />
    <script src="../JS/FoodTracker.js"></script>
    <style>
        .scrollable-table-wrapper {
            width: 90%;
            max-height: 400px;
            overflow-x: auto;
            overflow-y: auto;
            border: 1px solid #ddd;
        }

        table {
            border-collapse: collapse;
            width: 100%;
        }

        th, td {
            border: 1px solid white;
            padding: 8px;
            white-space: nowrap;
            overflow: auto;
            max-width: 200px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="display: grid; align-content:center; justify-items: center;">
        <div>
            <asp:Literal ID="Error" runat="server" Text=""></asp:Literal>
            <div id="error" style="color: red;"></div>
        </div>
        <form_title style="margin: 0;">
            Add Eaten Ingredient Or Meal
        </form_title>
    </div>
    <form_container>
        <form_content onsubmit="return chechInput()">
            <input_names>
                <label>Ingredient Eaten</label>
                <label>
                    Amount
                    <unit>(g)</unit></label>
            </input_names>
            <input_fields>
                <input type="Text" name="Ingredient" id="Ingredient" onchange="checkIngredient()" />
                <input type="Text" title="Enter amount in grams" name="iAmount" id="iAmount" onchange="checkiAmount()" />
            </input_fields>
            <input type="reset" name="reset" class="button" />
            <input type="submit" onclick="return checkInput()" class="button" name="addIngredient" value="Add Ingredient" />
        </form_content>

        <form_content onsubmit="return chechInput()">
            <input_names>
                <label>Meal Eaten</label>
                <label>
                    Amount
                    <unit>(% of recipe)</unit></label>
            </input_names>
            <input_fields>
                <input type="Text" name="Meal" id="Meal" onchange="checkMeal()" />
                <input type="Text" title="Enter portion of recipe in %" name="mAmount" id="mAmount" onchange="checkmAmount()" />
            </input_fields>
            <input type="reset" name="reset" class="button" />
            <input type="submit" onclick="return checkInput()" class="button" name="addMeal" value="Add Meal" />
        </form_content>
    </form_container>

    <hr style="margin: -20px 0 40px 0; width: 95%;" />

    <food_tracker_stats_container>

        <ingredient_stats_container class="stats_container">
            <strong>Ingredients Eaten Today:</strong>
            <asp:Literal runat="server" ID="IngredientStats" Text=""></asp:Literal>
            <input type="submit" class="button" name="clearIngredients" value="Clear Ingredients" />
        </ingredient_stats_container>

        <meal_stats_container class="stats_container">
            <strong>Meals Eaten Today:</strong>
            <asp:Literal runat="server" ID="MealStats" Text=""></asp:Literal>
            <input type="submit" class="button" name="clearMeals" value="Clear Meals" /></meal_stats_container>

        <nutrient_stats_container class="stats_container">
            <strong>Total Nutrients Eaten Today:</strong>
            <asp:Literal runat="server" ID="NutrientStats" Text=""></asp:Literal></nutrient_stats_container>
    </food_tracker_stats_container>

    <br />
    <hr style="margin: 40px 0 15px 0; width: 95%;" />

    <div style="display: grid; align-content: space-evenly; height: 900px; color: white; justify-items: center; margin: 10px 0 20px 0;">
        Ingredients
        <asp:Literal runat="server" ID="IngredientsTable"></asp:Literal>
        <br />
        Meals  
        <asp:Literal runat="server" ID="MealsTable"></asp:Literal>
    </div>
</asp:Content>
