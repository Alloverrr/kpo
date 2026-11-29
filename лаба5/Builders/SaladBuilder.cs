using System;
using System.Globalization;
using System.IO;
using ChefSaladBuilder.Models;

namespace ChefSaladBuilder.Builders
{
    public sealed class SaladBuilder
    {
        private readonly Salad _salad;

        public SaladBuilder(string saladTitle = "Средиземноморский салат")
        {
            _salad = new Salad(saladTitle);
        }

        public SaladBuilder Add(SaladIngredient ingredient)
        {
            _salad.AddIngredient(ingredient);
            return this;
        }

        public SaladBuilder LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Файл рецепта не найден.", filePath);

            foreach (string rawLine in File.ReadAllLines(filePath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string[] parts = line.Split('|');
                if (parts.Length < 4)
                    throw new FormatException($"Некорректная строка рецепта: \"{line}\"");

                string type = parts[0].Trim();
                string name = parts[1].Trim();
                double weight = double.Parse(parts[2].Trim(), CultureInfo.InvariantCulture);
                double kcalPer100g = double.Parse(parts[3].Trim(), CultureInfo.InvariantCulture);
                string extra = parts.Length > 4 ? parts[4].Trim() : string.Empty;

                SaladIngredient ingredient = type.ToLowerInvariant() switch
                {
                    "leafy" => new LeafyVegetable(name, weight, kcalPer100g, string.IsNullOrEmpty(extra) ? "рваные листья" : extra),
                    "fruit" => new FruitVegetable(
                     name,
                     weight,
                     kcalPer100g,
                     string.IsNullOrEmpty(extra) ? "кубики" : extra,
                     removeSeeds: parts.Length > 5 && bool.TryParse(parts[5].Trim(), out bool remSeeds) && remSeeds),

                    "root" => new RootVegetable(
                        name,
                        weight,
                        kcalPer100g,
                        string.IsNullOrEmpty(extra) ? "соломка" : extra,
                        isPeeled: !(parts.Length > 5 && bool.TryParse(parts[5].Trim(), out bool peeled) && !peeled)),
                    "cheese" => new CheeseIngredient(name, weight, kcalPer100g, string.IsNullOrEmpty(extra) ? "рассольный" : extra),
                    "dressing" => new DressingIngredient(
                        name,
                        weight,
                        kcalPer100g,
                        double.TryParse(extra, NumberStyles.Any, CultureInfo.InvariantCulture, out double factor) ? factor : 0.9),
                    "crouton" => new CroutonIngredient(name, weight, kcalPer100g, string.IsNullOrEmpty(extra) ? "классические" : extra),
                    _ => throw new InvalidOperationException($"Неизвестный тип ингредиента: \"{type}\"")
                };

                _salad.AddIngredient(ingredient);
            }

            return this;
        }

        public Salad Build()
        {
            return _salad;
        }
    }
}