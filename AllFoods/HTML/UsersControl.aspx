<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="UsersControl.aspx.cs" Inherits="AllFoods.HTML.Users_Control" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Extra.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="display: grid; justify-content:center; margin: 10px 0; width: 100%; color: white;">
        <h3 style="text-align: center;">Users Table</h3>
        <asp:Literal runat="server" ID="UsersTable"></asp:Literal>
    </div>
    <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; margin: 5px 0 10px">
            <div style="display: flex; align-items: center; width: 100%; color: white;">
                <label>ID</label>
                <input type="number" name="ID" id="ID" />
            </div>
            <input type="submit" class="button" name="DltUsr" value="Delete User" />
        </div>
</asp:Content>
