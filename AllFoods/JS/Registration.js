let nameFlag = false;
let emailFlag = false;
let passwordFlag = false;
let cPasswordFlag = false;

function clearError() {
    let error = document.getElementById("error");
    error.innerText = "";
}
function checkInput() {
    return nameFlag && emailFlag && passwordFlag && cPasswordFlag;
}
function checkName() {
    let name = document.getElementById('Name').value;
    nameFlag = name == name.replace("'", "") && name == name.replace("\"", "") && name.length > 3;
    if (!nameFlag) {
        let error = document.getElementById("error");
        error.innerText = "Invalid Name";
    }
}
function checkEmail() {
    const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    let email = document.getElementById("Email").value

    emailFlag = emailPattern.test(email);
    if (!emailFlag) {
        let error = document.getElementById("error");
        error.innerText = "Invalid Email";
    }
}
function checkPassword() {
    let password = document.getElementById("Password").value;
    passwordFlag = /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).{8,12}$/.test(password) && password == password.replace("'", "") && password == password.replace("\"", "");
    if (!passwordFlag) {
        let error = document.getElementById("error");
        error.innerText = "Invalid Password";
    }
}
function checkCPassword() {
    let password = document.getElementById("Password").value;
    let cPassword = document.getElementById("cPassword").value;
    cPasswordFlag = password == cPassword;

    if (!cPassword) {
        let error = document.getElementById("error");
        error.innerText = "Passwords aren't matching";
    }
} 
