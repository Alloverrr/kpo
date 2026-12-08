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

        ValidateProduct(product);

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

        ValidateProduct(p);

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

            ValidateMembershipDates(startDate, endDate);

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

    public List<Order> GetClientOrders(Guid clientId) =>
        _state.Orders.Where(o => o.ClientId == clientId).OrderByDescending(o => o.CreatedAt).ToList();

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Название товара или услуги не может быть пустым.", nameof(product));

        if (product.Price < 0)
            throw new ArgumentOutOfRangeException(nameof(product.Price), "Цена не может быть отрицательной.");

        if (product.StockQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(product.StockQuantity), "Остаток на складе не может быть отрицательным.");

        if (product.SessionsCount < 0)
            throw new ArgumentOutOfRangeException(nameof(product.SessionsCount), "Количество занятий не может быть отрицательным.");

        if (product.ValidityDays < 0)
            throw new ArgumentOutOfRangeException(nameof(product.ValidityDays), "Срок действия не может быть отрицательным.");
    }

    private static void ValidateMembershipDates(DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("Дата окончания абонемента не может быть раньше даты начала.");
    }
}