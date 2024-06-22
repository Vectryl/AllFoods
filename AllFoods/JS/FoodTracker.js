let ingredientFlag = false;
let iAmountFlag = false;
let mealFlag = false;
let mAmountFlag = false;

function checkInput() {
    let ingrAdd = ingredientFlag && iAmountFlag;
    let mealAdd = mealFlag && mAmountFlag;
    return (ingrAdd || mealAdd) && !(ingrAdd && mealAdd);
}
function checkIngredient() {
    let ingredient = document.getElementById('Ingredient').value;
    ingredientFlag = ingredient != null && ingredient != "";
}
function checkMeal() {
    let meal = document.getElementById('Meal').value;
    mealFlag = meal != null && meal != "";
}
function checkiAmount() {
    let num = parseFloat(document.getElementById("iAmount").value);

    // Check if the parsed value is a number and not NaN
    iAmountFlag = !isNaN(num) && typeof num === 'number';
    if (!iAmountFlag)
        document.getElementById("error").innerText = "Amount must be a number";
    else
        document.getElementById("error").innerText = "";
}
function checkmAmount() {
    let num = parseFloat(document.getElementById("mAmount").value);

    // Check if the parsed value is a number and not NaN
    mAmountFlag = !isNaN(num) && typeof num === 'number';
    if (!mAmountFlag)
        document.getElementById("error").innerText = "Amount must be a number";
    else
        document.getElementById("error").innerText = "";
}
