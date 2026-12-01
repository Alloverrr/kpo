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
        _state = state;
        _auth = auth;
    }

    public void AddOrUpdateProduct(Product product)
    {
        _auth.EnsureRole(UserRole.Admin);

        var existing = _state.Catalog.FirstOrDefault(p => p.Id == product.Id);
        if (existing == null)
            _state.Catalog.Add(product);
        else
        {
            existing.Name = product.Name;
            existing.Type = product.Type;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.SessionsCount = product.SessionsCount;
            existing.ValidityDays = product.ValidityDays;
        }
    }

    public Order BuyProduct(Client c, Product p, int qty)
    {
        _auth.EnsureRole(UserRole.Client);

        if (qty <= 0)
            throw new InvalidOperationException("Количество должно быть больше нуля.");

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
            var membership = new Membership
            {
                ClientId = c.Id,
                Title = p.Name,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(p.ValidityDays > 0 ? p.ValidityDays : 30),
                RemainingSessions = (p.SessionsCount > 0 ? p.SessionsCount : 1) * qty,
                Status = MembershipStatus.Active
            };
            _state.Memberships.Add(membership);
        }

        return order;
    }

    public List<Order> GetClientOrders(Guid clientId) =>
        _state.Orders.Where(o => o.ClientId == clientId).OrderByDescending(o => o.CreatedAt).ToList();
}