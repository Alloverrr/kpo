using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;

namespace FitnessClubApp.Storage;

public class JsonFileStore
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public JsonFileStore(string filePath = "club_data.json")
    {
        _filePath = filePath;
    }

    public void Save(ClubState state)
    {
        var dto = new FlatClubFileDto
        {
            SchemaVersion = 1,
            Users = state.Users.Select(u => new FlatUserDto
            {
                Id = u.Id,
                Role = u.Role.ToString().ToLowerInvariant(),
                FullName = u.FullName,
                Login = u.Login,
                Password = u.Password,
                Phone = u.Phone,
                Specialization = (u as Trainer)?.Specialization
            }).ToList(),
            Catalog = state.Catalog,
            Memberships = state.Memberships,
            Sessions = state.Sessions,
            Bookings = state.Bookings,
            Orders = state.Orders
        };

        var json = JsonSerializer.Serialize(dto, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    public ClubState Load()
    {
        if (!File.Exists(_filePath))
            return SeedInitialData();

        var json = File.ReadAllText(_filePath);
        var dto = JsonSerializer.Deserialize<FlatClubFileDto>(json, JsonOptions);
        if (dto == null)
            return SeedInitialData();

        var state = new ClubState
        {
            Catalog = dto.Catalog ?? new(),
            Memberships = dto.Memberships ?? new(),
            Sessions = dto.Sessions ?? new(),
            Bookings = dto.Bookings ?? new(),
            Orders = dto.Orders ?? new()
        };

        foreach (var u in dto.Users ?? new())
        {
            User user = u.Role.ToLowerInvariant() switch
            {
                "trainer" => new Trainer { Specialization = u.Specialization ?? string.Empty },
                "admin" => new Admin(),
                _ => new Client()
            };
            user.Id = u.Id;
            user.FullName = u.FullName;
            user.Login = u.Login;
            user.Password = u.Password;
            user.Phone = u.Phone;
            state.Users.Add(user);
        }

        return state;
    }

    private ClubState SeedInitialData()
    {
        var state = new ClubState();
        var admin = new Admin { FullName = "Администратор Клуба", Login = "admin", Password = "123", Phone = "+375291112233" };
        var trainer = new Trainer { FullName = "Иван Петров", Login = "trainer", Password = "123", Phone = "+375292223344", Specialization = "Силовой тренинг" };
        var client = new Client { FullName = "Анна Смирнова", Login = "client", Password = "123", Phone = "+375293334455" };

        state.Users.AddRange(new User[] { admin, trainer, client });
        state.Catalog.AddRange(new[]
        {
            new Product { Name = "Абонемент на 8 занятий", Type = ProductType.Membership, Price = 120m, StockQuantity = 999, SessionsCount = 8, ValidityDays = 30 },
            new Product { Name = "Безлимит на 30 дней", Type = ProductType.Membership, Price = 180m, StockQuantity = 999, SessionsCount = 30, ValidityDays = 30 },
            new Product { Name = "Персональная тренировка", Type = ProductType.PersonalTraining, Price = 45m, StockQuantity = 999, SessionsCount = 1, ValidityDays = 14 },
            new Product { Name = "Протеиновый батончик", Type = ProductType.Goods, Price = 6m, StockQuantity = 50 }
        });

        state.Memberships.Add(new Membership
        {
            ClientId = client.Id,
            Title = "Абонемент на 8 занятий",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            RemainingSessions = 8
        });

        state.Sessions.Add(new TrainingSession
        {
            TrainerId = trainer.Id,
            Title = "Функциональный тренинг",
            Direction = "Функционал",
            HallName = "Зал №1",
            StartTime = DateTime.Today.AddDays(1).AddHours(18),
            DurationMinutes = 60,
            MaxParticipants = 12
        });

        Save(state);
        return state;
    }

    private class FlatClubFileDto
    {
        public int SchemaVersion { get; set; } = 1;
        public List<FlatUserDto> Users { get; set; } = new();
        public List<Product> Catalog { get; set; } = new();
        public List<Membership> Memberships { get; set; } = new();
        public List<TrainingSession> Sessions { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }

    private class FlatUserDto
    {
        public Guid Id { get; set; }
        public string Role { get; set; } = "client";
        public string FullName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Specialization { get; set; }
    }
}