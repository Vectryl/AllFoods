using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AllFoods.DataTypes
{
    public class Ingredient
    {
        // name of the ingredient
        private string _name;

        // calories per 100g
        private int _calories;

        // each cell is containing a value for a nutrient in the same order as the table stores them
        private double[] _nutrientValues;

        // builds an ingredient object with the specified data
        public Ingredient(string name, int calories, double[] nutrientValues)
        {
            _name = name;
            _calories = calories;
            _nutrientValues = nutrientValues;
        }

        // propeties corresponding to the stored values
        public string Name
        {
            get { return _name; }
        }
        public int Calories
        {
            get { return _calories; }
        }
        public double[] NutrientValues
        {
            get
            {
                double[] clone = new double[_nutrientValues.Length];
                for (int i = 0; i < clone.Length; i++)
                    clone[i] = _nutrientValues[i];
                return clone;
            }
        }
    }
}