<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ContactUs.aspx.cs" Inherits="AllFoods.HTML.ContactUs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        Content_Container {
            display: grid;
            align-content: space-evenly;
            justify-items: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="contact_info" style="color: white;">
        You may approach me at school or ask my friends for my phone number, here's a guide on how to approach humans:
    </div>
    <div class="container">
        <iframe width="1200" height="675" src="https://www.youtube.com/embed/KPxzlGPrM3A" title="YouTube video player"
            frameborder="0" 
            allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share; allowfullscreen"></iframe>
    </div>
</asp:Content>
