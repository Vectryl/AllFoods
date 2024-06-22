<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="AllFoods.HTML.Test" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Test.css" rel="stylesheet" />
    <link href="../CSS/Extra.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Literal runat="server" ID="Message"></asp:Literal>
    <test_container>
        <asp:Literal runat="server" ID="TestContainer">
        </asp:Literal>
    </test_container>
</asp:Content>
