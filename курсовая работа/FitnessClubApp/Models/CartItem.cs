namespace FitnessClubApp.Models;

public class CartItem(Product product, int quantity)
{
    public Product Product { get; } = product ?? throw new ArgumentNullException(nameof(product));
    public int Quantity { get; set; } = quantity;

    public decimal Total => Product.Price * Quantity;
}