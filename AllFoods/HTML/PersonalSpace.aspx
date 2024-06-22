<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="PersonalSpace.aspx.cs" Inherits="AllFoods.HTML.PersonalSpace" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Extra.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="display: grid; align-content: space-evenly; justify-items: center; height: 600px; color: white;">
        <div>
            <a href="ChangePersonalInformation.aspx" style="color: white; text-decoration: none;">Change Personal Information</a>
        </div>
        <div>
            <input type="submit" name="DltAcc" value="Delete Account" class="button" />
        </div>
        <div >
            Best Test Score - 
            <asp:Literal runat="server" ID="UserBestTestScore"></asp:Literal>
        </div>
    </div>
    
</asp:Content>
