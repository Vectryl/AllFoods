using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace AllFoods.DataTypes
{
    public class Question
    {
        //
        // values for the question
        private string _question;
        private string _correctAnswer;
        private string[] _possibleAnswers; // contains the correct answer

        public Question(string question, string correctAnswer, string[] possibleAnswers)
        {
            this._question = question;
            this._correctAnswer = correctAnswer;
            if (possibleAnswers.Length == 2)
                this._possibleAnswers = new string[] { possibleAnswers[0], possibleAnswers[1] };

            else
                this._possibleAnswers = new string[] { possibleAnswers[0], possibleAnswers[1], possibleAnswers[2], possibleAnswers[3] };

        }

        //
        // properties corresponding to the values
        public string QuestionData
        {
            get { return _question; }
        }
        public string CorrectAnswer
        {
            get { return _correctAnswer; }
        }
        public string[] PossibleAnswers
        {
            get
            {
                if (_possibleAnswers.Length == 2)
                {
                    return new string[] { _possibleAnswers[0], _possibleAnswers[1] };
                }
                return
                    new string[] { _possibleAnswers[0], _possibleAnswers[1], _possibleAnswers[2], _possibleAnswers[3] };
            }
        } // returns a copy

        //
        // assuming no question has the same question itself and correct answer as another
        // it returns whether or not they are the same
        public bool Equals(Question other)
        {
            return this.QuestionData == other.QuestionData && this.CorrectAnswer == other.CorrectAnswer;
        }

        //
        // returns a string with html tags containing the data
        public string ToString(int group, int id)
        {
            StringBuilder htmlBuilder = new StringBuilder();

            htmlBuilder.Append(" <question style=\"display: grid; justify-items: center;\">");
            htmlBuilder.Append("<div class=\"questionData\">" + this._question + "</div><div class=\"radio-group\">");

            for (int i = 0; i < this._possibleAnswers.Length; i++)
            {
                htmlBuilder.Append("<input class=\"radio-input\" name=\"radio-group" + group + "\" id=\"radio" + id + i + "\" type=\"radio\" value=\"" + this._possibleAnswers[i] + "\">");
                htmlBuilder.Append("<label class=\"radio-label\" for=\"radio" + id + i + "\">");
                htmlBuilder.Append("<span class=\"radio-inner-circle\"></span>");
                htmlBuilder.Append(this._possibleAnswers[i]);
                htmlBuilder.Append("</label>");
            }

            htmlBuilder.Append("</div>");
            htmlBuilder.Append("</question>");

            return htmlBuilder.ToString();
        }
    }
}