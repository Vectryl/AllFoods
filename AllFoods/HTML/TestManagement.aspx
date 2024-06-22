<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="TestManagement.aspx.cs" Inherits="AllFoods.HTML.TestManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../CSS/Extra.css" rel="stylesheet" />
    <script src="../JS/TestManagement.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Literal ID="Error" runat="server" Text=""></asp:Literal>
    <div id="error" style="color: red;"></div>

    <form_container style="height: 273px;">
        <form_content>
            <form_name>Add Boolean Question</form_name>
            <input_names>
                <label>Question</label>
                <label>Correct Answer</label>
                <label>Wrong Answer</label>
            </input_names>
            <input_fields>
                <input type="Text" name="bQuestion" id="bQuestion" onchange="checkbQuestion()" />
                <input type="Text" name="bCorrectAnswer" id="bCorrectAnswer" onchange="checkbCorrectAnswer()" />
                <input type="Text" name="bWrongAnswer" id="bWrongAnswer" onchange="checkbWrongAnswer()" />
            </input_fields>
            <input type="reset" name="reset" class="button" />
            <input type="submit" class="button" name="AddBooleanQuestion" value="Add Question" onclick="return checkInput()" />
        </form_content>

        <form_content>
            <form_name>Add Question</form_name>
            <input_names>
                <label>Question</label>
                <label>Correct Answer</label>
                <label>Wrong Answer 1</label>
                <label>Wrong Answer 2</label>
                <label>Wrong Answer 3</label>
            </input_names>
            <input_fields>
                <input type="Text" name="Question" id="Question" onchange="checkQuestion()" />
                <input type="Text" name="CorrectAnswer" id="CorrectAnswer" onchange="checkCorrectAnswer()" />
                <input type="Text" name="WrongAnswer1" id="WrongAnswer1" onchange="checkWrongAnswers()" />
                <input type="Text" name="WrongAnswer2" id="WrongAnswer2" onchange="checkWrongAnswers()" />
                <input type="Text" name="WrongAnswer3" id="WrongAnswer3" onchange="checkWrongAnswers()" />
            </input_fields>
            <input type="reset" name="reset" class="button" />
            <input type="submit" class="button" name="AddQuestion" value="Add Question" onclick="return checkInput()" />
        </form_content>
    </form_container>

    <hr style="margin: -20px 0 40px 0; width: 95%;" />

    <div style="display: grid; justify-items: center; color: white;">
    <table_container>
        <h3 style="text-align: center;">Questions</h3>
        <br />
        <asp:literal runat="server" ID="QuestionsTable"></asp:literal>
    </table_container>
    <br />
    <div style="display: flex; flex-direction: column; justify-content: center; align-items: center; margin: 5px 0 10px">
            <div style="display: flex; align-items: center;">
                <label>Question</label>
                <input type="text" name="dQuestion" id="dQuestion" />
            </div>
            <input type="submit" class="button" name="DltQ" value="Delete Question" />
        </div>
        </div>
</asp:Content>
