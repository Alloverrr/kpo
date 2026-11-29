using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public ProductType Type { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int SessionsCount { get; set; }
    public int ValidityDays { get; set; }
}