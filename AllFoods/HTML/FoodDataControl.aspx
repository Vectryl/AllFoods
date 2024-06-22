<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="FoodDataControl.aspx.cs" Inherits="AllFoods.HTML.FoodDataControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Extra.css" rel="stylesheet" />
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
    <asp:Literal ID="Error" runat="server" Text=""></asp:Literal>
    <form_container style="display: flex; flex-direction: column; flex-wrap: wrap; justify-content: space-evenly; align-items: center; margin: 0; width: 100%;">
        <form_name style="font-size: 1em;">Enter URL From FatSecret</form_name>
        <input type="text" name="url" />
        <input type="submit" class="button" value="Fetch">
    </form_container>
    <hr style="width: 95%;" />
    <table_container>
        <h3 style="text-align: center;">Ingredients Table</h3>
        <asp:Literal runat="server" ID="IngredientsTable"></asp:Literal>
        <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; margin: 5px 0 10px">
            <div style="display: flex; align-items: center;">
                <label>ID</label>
                <input type="number" name="iId" id="iId" />
            </div>
            <input type="submit" class="button" name="RmvIng" value="Remove Ingredient" />
        </div>
    </table_container>
    <hr style="width: 95%;" />
    <table_container>
        <h3 style="text-align: center;">Meals Table</h3>
        <asp:Literal runat="server" ID="MealsTable"></asp:Literal>
        <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; margin: 5px 0 10px">
            <div style="display: flex; align-items: center;">
                <label>ID</label>
                <input type="number" name="mId" id="mId" />
            </div>
            <input type="submit" class="button" name="RmvMeal" value="Remove Meal" />
        </div>
    </table_container>
</asp:Content>
