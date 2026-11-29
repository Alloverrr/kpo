using System;
using System.Collections.Generic;
using System.Linq;

namespace ChefSaladBuilder.Models
{
    public enum IngredientSortCriterion
    {
        Calories,
        Weight,
        Name
    }

    public sealed class Salad
    {
        private readonly List<SaladIngredient> _ingredients = new List<SaladIngredient>();

        public string Title { get; }
        public IReadOnlyList<SaladIngredient> Ingredients => _ingredients;

        public Salad(string title = "Авторский салат")
        {
            Title = string.IsNullOrWhiteSpace(title) ? "Авторский салат" : title.Trim();
        }

        public void AddIngredient(SaladIngredient ingredient)
        {
            if (ingredient == null)
                throw new ArgumentNullException(nameof(ingredient));

            _ingredients.Add(ingredient);
        }

        public double GetTotalWeight()
        {
            return _ingredients.Sum(item => item.WeightGrams);
        }

        public double GetTotalCalories()
        {
            return _ingredients.Sum(item => item.CalculateCalories());
        }

        public IReadOnlyList<Vegetable> GetVegetables()
        {
            return _ingredients.OfType<Vegetable>().ToList();
        }

        public IReadOnlyList<Vegetable> GetSortedVegetables(IngredientSortCriterion criterion)
        {
            IEnumerable<Vegetable> vegetables = GetVegetables();

            return criterion switch
            {
                IngredientSortCriterion.Calories => vegetables.OrderBy(v => v.CalculateCalories()).ToList(),
                IngredientSortCriterion.Weight => vegetables.OrderBy(v => v.WeightGrams).ToList(),
                IngredientSortCriterion.Name => vegetables.OrderBy(v => v.Name, StringComparer.CurrentCulture).ToList(),
                _ => vegetables.ToList()
            };
        }

        public IReadOnlyList<Vegetable> FindVegetablesByCaloriesRange(double minCalories, double maxCalories)
        {
            if (minCalories > maxCalories)
                throw new ArgumentException("Минимальная калорийность не может превышать максимальную.");

            return GetVegetables()
                .Where(v =>
                {
                    double calories = v.CalculateCalories();
                    return calories >= minCalories && calories <= maxCalories;
                })
                .ToList();
        }
    }
}