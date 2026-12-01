using System;
using System.IO;
using ChefSaladBuilder.Builders;
using ChefSaladBuilder.Models;

namespace ChefSaladBuilder
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string recipePath = Path.Combine(AppContext.BaseDirectory, "salad_recipe.txt");
            Salad salad = BuildSampleSalad(recipePath);

            Console.WriteLine($"=== {salad.Title} ===");
            Console.WriteLine($"Итого: {salad.GetTotalWeight():F0} г, {salad.GetTotalCalories():F1} ккал\n");

            Console.WriteLine("Состав салата:");
            foreach (SaladIngredient item in salad.Ingredients)
            {
                Console.WriteLine($"  * {item}");
            }

            Console.WriteLine("\nОвощи по возрастанию калорийности:");
            foreach (Vegetable veg in salad.GetSortedVegetables(IngredientSortCriterion.Calories))
            {
                Console.WriteLine($"  * {veg}");
            }

            double minKcal = 10.0;
            double maxKcal = 15.0;
            Console.WriteLine($"\nОвощи с калорийностью от {minKcal:F1} до {maxKcal:F1} ккал:");
            var matching = salad.FindVegetablesByCaloriesRange(minKcal, maxKcal);
            if (matching.Count == 0)
            {
                Console.WriteLine("  (ничего не найдено)");
            }
            else
            {
                foreach (Vegetable veg in matching)
                {
                    Console.WriteLine($"  * {veg}");
                }
            }
        }

        private static Salad BuildSampleSalad(string recipePath)
        {
            var builder = new SaladBuilder("Лёгкий овощной салат с фетой");

            if (File.Exists(recipePath))
            {
                return builder.LoadFromFile(recipePath).Build();
            }

            return builder
                .Add(new LeafyVegetable("Салат айсберг", 80, 14))
                .Add(new FruitVegetable("Томаты черри", 120, 18, "половинки"))
                .Add(new FruitVegetable("Огурец", 100, 15, "полукольца"))
                .Add(new RootVegetable("Морковь", 60, 35, "соломка"))
                .Add(new CheeseIngredient("Фета", 50, 264, "рассольный"))
                .Add(new DressingIngredient("Оливковое масло", 15, 884, 0.9))
                .Build();
        }
    }
}