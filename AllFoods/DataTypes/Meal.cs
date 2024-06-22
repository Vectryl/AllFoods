using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AllFoods.DataTypes
{
    public class Meal
    {
        // name of the meal
        private string _name;

        // the ingredients used for the meal.
        // mul(amount in grams / 100)*ingredientID+mul(amount in grams / 100)*ingredientID+.....
        private string _ingredients;

        public Meal(string name, string ingredients)
        {
            _name = name;
            _ingredients = ingredients;
        }

        // properties corresponding to the stored values
        public String Name
        {
            get { return _name; }
        }
        public string ingredients
        {
            get { return _ingredients; }
        }
    }
}