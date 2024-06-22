let emailFlag = false;
let passwordFlag = false;

function clearError() {
    let error = document.getElementById("error");
    error.innerText = "";
}
function checkInput() {
    return emailFlag && passwordFlag;
}
function checkEmail() {
    const emailPattern = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
    let email = document.getElementById("Email").value

    emailFlag = emailPattern.test(email);
    if (!emailFlag) {
        let error = document.getElementById("error");
        error.innerText = "Invalid Email";
    }
    else { clearError(); }
}
function checkPassword() {
    let password = document.getElementById("Password").value;
    passwordFlag = /^(?=.*\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9]).{8,12}$/.test(password) && password == password.replace("'", "") && password == password.replace("\"", "");
    if (!passwordFlag) {
        let error = document.getElementById("error");
        error.innerText = "Invalid Password";
    }
    else { clearError(); }
}