let QuestionFlag = false;
let CorrectAnswerFlag = false;
let WrongAnswersFlag = false;

let bQuestionFlag = false;
let bCorrectAnswerFlag = false;
let bWrongAnswerFlag = false;

// only returns true where there is enough data for ONE of the 2 types of questions
function checkInput() {
    let qAdd = QuestionFlag && CorrectAnswerFlag && WrongAnswersFlag;
    let bQAdd = bQuestionFlag && bCorrectAnswerFlag && bWrongAnswerFlag;
    return (qAdd || bQAdd) && !(qAdd && bQAdd);
}

// checking if there is enough data for a 4 choice question
function checkQuestion() {
    let q = document.getElementById("Question").value;
    QuestionFlag = q != null && q != "" && q.length < 51;
}
function checkCorrectAnswer() {
    let a = document.getElementById("CorrectAnswer").value;
    CorrectAnswerFlag = a != null && a != "" && a.length < 11;
}
function checkWrongAnswers() {
    let a = document.getElementById("WrongAnswer1").value;
    let b = document.getElementById("WrongAnswer2").value;
    let c = document.getElementById("WrongAnswer3").value;
    WrongAnswersFlag = (a != null && a != "" && a.length < 11) && (b != null && b != "" && b.length < 11) && (c != null && c != "" && c.length < 11);
}

// checking if there is enough data for a boolean question
function checkbQuestion() {
    let q = document.getElementById("bQuestion").value;
    bQuestionFlag = q != null && q != "" && q.length < 51;
}
function checkbCorrectAnswer() {
    let a = document.getElementById("bCorrectAnswer").value;
    bCorrectAnswerFlag = a != null && a != "" && a.length < 11;
}
function checkbWrongAnswer() {
    let a = document.getElementById("bWrongAnswer").value;
    bWrongAnswerFlag = a != null && a != "" && a.length < 11;
}