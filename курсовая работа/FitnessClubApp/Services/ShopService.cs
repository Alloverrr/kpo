using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class ShopService
{
    private readonly ClubState _state;
    private readonly AuthService _auth;

    public ShopService(ClubState state, AuthService auth)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
    }

    public void AddOrUpdateProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _auth.EnsureRole(UserRole.Admin);
        NormalizeByType(product);
        DomainValidator.ValidateProduct(product);

        var existing = _state.Catalog.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null)
        {
            _state.Catalog.Add(product);
        }
        else
        {
            existing.Name = product.Name.Trim();
            existing.Type = product.Type;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.SessionsCount = product.SessionsCount;
            existing.ValidityDays = product.ValidityDays;
        }
    }

    public void DeleteProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        _auth.EnsureRole(UserRole.Admin);

        _state.Catalog.Remove(product);
    }
    public Order BuyProduct(Client c, Product p, int qty)
    {
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(p);
        _auth.EnsureRole(UserRole.Client);

        DomainValidator.ValidateProduct(p);

        if (qty <= 0)
            throw new ArgumentOutOfRangeException(nameof(qty), "Количество должно быть больше нуля.");

        if (p.Type == ProductType.Goods && p.StockQuantity < qty)
            throw new InvalidOperationException("Недостаточно товара на складе.");

        var order = new Order
        {
            ClientId = c.Id,
            ProductId = p.Id,
            ProductNameSnapshot = p.Name,
            PriceAtPurchase = p.Price,
            Quantity = qty,
            CreatedAt = DateTime.Now
        };

        order.Pay();
        _state.Orders.Add(order);

        if (p.Type == ProductType.Goods)
        {
            p.StockQuantity -= qty;
        }
        else if (p.Type == ProductType.Membership || p.Type == ProductType.PersonalTraining)
        {
            DateTime startDate = DateTime.Today;
            int days = p.ValidityDays > 0 ? p.ValidityDays : 30;
            DateTime endDate = startDate.AddDays(days);

            DomainValidator.ValidateMembershipDates(startDate, endDate);

            var membership = new Membership
            {
                ClientId = c.Id,
                Title = p.Name,
                IsPersonal = p.Type == ProductType.PersonalTraining,
                StartDate = startDate,
                EndDate = endDate,
                RemainingSessions = (p.SessionsCount > 0 ? p.SessionsCount : 1) * qty,
                Status = MembershipStatus.Active
            };
            _state.Memberships.Add(membership);
        }

        return order;
    }
    public List<Order> BuyCart(Client c, IReadOnlyList<CartItem> items)
    {
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(items);
        _auth.EnsureRole(UserRole.Client);

        if (items.Count == 0)
            throw new InvalidOperationException("Корзина пуста.");

        foreach (var item in items)
        {
            DomainValidator.ValidateProduct(item.Product);
            if (item.Quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(items), "Количество должно быть больше нуля.");
        }

        foreach (var group in items
                     .Where(i => i.Product.Type == ProductType.Goods)
                     .GroupBy(i => i.Product.Id))
        {
            var product = group.First().Product;
            int needed = group.Sum(i => i.Quantity);
            if (product.StockQuantity < needed)
                throw new InvalidOperationException(
                    $"Недостаточно товара «{product.Name}» на складе (в наличии {product.StockQuantity} шт.).");
        }

        var orders = new List<Order>();
        foreach (var item in items)
            orders.Add(BuyProduct(c, item.Product, item.Quantity));

        return orders;
    }
    private static void NormalizeByType(Product p)
    {
        switch (p.Type)
        {
            case ProductType.Goods:
                p.SessionsCount = 0; p.ValidityDays = 0; break;
            case ProductType.Membership:
                p.StockQuantity = 0; break;
            case ProductType.PersonalTraining:
                p.StockQuantity = 0; p.SessionsCount = 1; break;
        }
    }
    public List<Order> GetClientOrders(Guid clientId) =>
        _state.Orders.Where(o => o.ClientId == clientId).OrderByDescending(o => o.CreatedAt).ToList();

}