namespace FitnessClubApp.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public decimal PriceAtPurchase { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsPaid { get; set; }

    public decimal TotalAmount => PriceAtPurchase * Quantity;

    public void Pay() => IsPaid = true;
}