using System;

namespace ChefSaladBuilder.Models
{
    public abstract class SaladIngredient
    {
        public string Name { get; }
        public double WeightGrams { get; }
        public double CaloriesPer100Grams { get; }

        protected SaladIngredient(string name, double weightGrams, double caloriesPer100Grams)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название ингредиента не может быть пустым.", nameof(name));
            if (weightGrams <= 0)
                throw new ArgumentOutOfRangeException(nameof(weightGrams), "Вес должен быть больше нуля.");
            if (caloriesPer100Grams < 0)
                throw new ArgumentOutOfRangeException(nameof(caloriesPer100Grams), "Калорийность не может быть отрицательной.");

            Name = name.Trim();
            WeightGrams = weightGrams;
            CaloriesPer100Grams = caloriesPer100Grams;
        }

        public virtual double CalculateCalories()
        {
            return WeightGrams * CaloriesPer100Grams / 100.0;
        }

        public override string ToString()
        {
            return $"{Name} ({WeightGrams:F0} г, {CalculateCalories():F1} ккал)";
        }
    }
}