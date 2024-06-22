<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="AllFoods.HTML.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Registration.css" rel="stylesheet" />
    <script src="../JS/Login.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form_container>
        <form_title>
            Login
        </form_title>
        <div id="error" style="color: red;"></div>
        <asp:Literal ID="Error" runat="server" Text=""></asp:Literal>
        <form_content onsubmit="return chechInput()">
            <input_names>
                <label>Email </label>
                <label>Password </label>
            </input_names>
            <input_fields>
                <input type="email" name="Email" id="Email" onchange="checkEmail()" />
                <input type="password" title="must contain 1 lowercase letter, 1 uppercase letter, 1 number, 1 special character, between 8-12 characters" name="Password" id="Password" onchange="checkPassword()" />
            </input_fields>
            <input type="reset" name="reset" class="button" />
            <input type="submit" onclick="return checkInput()" class="button" name="submit" value="submit" />
        </form_content>
    </form_container>
</asp:Content>
