using System;

namespace ChefSaladBuilder.Models
{
    public abstract class Vegetable : SaladIngredient
    {
        public string CutStyle { get; }

        protected Vegetable(string name, double weightGrams, double caloriesPer100Grams, string cutStyle)
            : base(name, weightGrams, caloriesPer100Grams)
        {
            CutStyle = string.IsNullOrWhiteSpace(cutStyle) ? "произвольная нарезка" : cutStyle.Trim();
        }

        public override string ToString()
        {
            return $"{Name} [{CutStyle}] — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }

    public sealed class LeafyVegetable : Vegetable
    {
        public LeafyVegetable(string name, double weightGrams, double caloriesPer100Grams, string cutStyle = "рваные листья")
            : base(name, weightGrams, caloriesPer100Grams, cutStyle)
        {
        }
    }

    public sealed class FruitVegetable : Vegetable
    {
        public bool RemoveSeeds { get; }

        public FruitVegetable(string name, double weightGrams, double caloriesPer100Grams, string cutStyle = "кубики", bool removeSeeds = false)
            : base(name, weightGrams, caloriesPer100Grams, cutStyle)
        {
            RemoveSeeds = removeSeeds;
        }

        public override string ToString()
        {
            string seedNote = RemoveSeeds ? ", без семян" : string.Empty;
            return $"{Name} [{CutStyle}{seedNote}] — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }

    public sealed class RootVegetable : Vegetable
    {
        public bool IsPeeled { get; }

        public RootVegetable(
            string name,
            double weightGrams,
            double caloriesPer100Grams,
            string cutStyle = "соломка",
            bool isPeeled = true)
            : base(name, weightGrams, caloriesPer100Grams, cutStyle)
        {
            IsPeeled = isPeeled;
        }

        public override string ToString()
        {
            string peelNote = IsPeeled ? "очищ." : "неочищ.";
            return $"{Name} [{CutStyle}, {peelNote}] — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }
}