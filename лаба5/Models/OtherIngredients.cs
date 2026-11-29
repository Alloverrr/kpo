using System;

namespace ChefSaladBuilder.Models
{
    public sealed class CheeseIngredient : SaladIngredient
    {
        public string CheeseType { get; }

        public CheeseIngredient(string name, double weightGrams, double caloriesPer100Grams, string cheeseType = "рассольный")
            : base(name, weightGrams, caloriesPer100Grams)
        {
            CheeseType = string.IsNullOrWhiteSpace(cheeseType) ? "сыр" : cheeseType.Trim();
        }

        public override string ToString()
        {
            return $"{Name} (сыр: {CheeseType}) — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }

    public sealed class DressingIngredient : SaladIngredient
    {
        // Например, лёгкий коэффициент впитывания/потерь на стенках миски
        public double AbsorptionFactor { get; }

        public DressingIngredient(string name, double weightGrams, double caloriesPer100Grams, double absorptionFactor = 0.9)
            : base(name, weightGrams, caloriesPer100Grams)
        {
            AbsorptionFactor = absorptionFactor > 0 ? absorptionFactor : 1.0;
        }

        public override double CalculateCalories()
        {
            return base.CalculateCalories() * AbsorptionFactor;
        }

        public override string ToString()
        {
            return $"{Name} (заправка) — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }

    public sealed class CroutonIngredient : SaladIngredient
    {
        public string Flavor { get; }

        public CroutonIngredient(string name, double weightGrams, double caloriesPer100Grams, string flavor = "чеснок и травы")
            : base(name, weightGrams, caloriesPer100Grams)
        {
            Flavor = string.IsNullOrWhiteSpace(flavor) ? "классические" : flavor.Trim();
        }

        public override string ToString()
        {
            return $"{Name} (гренки: {Flavor}) — {WeightGrams:F0} г, {CalculateCalories():F1} ккал";
        }
    }
}