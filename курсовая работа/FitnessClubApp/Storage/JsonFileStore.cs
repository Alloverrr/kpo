using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Services;

namespace FitnessClubApp.Storage;

public class JsonFileStore
{
    private readonly string _filePath;
    private readonly FileLogger _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public JsonFileStore(string filePath = "club_data.json", FileLogger? logger = null)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath) ? "club_data.json" : filePath;
        _logger = logger ?? new FileLogger();
    }

    public void Save(ClubState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        try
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

            string json = JsonSerializer.Serialize(dto, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            _logger.Error(nameof(Save), ex);
            throw;
        }
    }

    public ClubState Load()
    {
        if (!File.Exists(_filePath))
            return SeedInitialData();

        try
        {
            string json = File.ReadAllText(_filePath);
            var dto = JsonSerializer.Deserialize<FlatClubFileDto>(json, JsonOptions);
            if (dto == null)
                return SeedInitialData();

            var state = new ClubState
            {
                Catalog = dto.Catalog ?? [],
                Memberships = dto.Memberships ?? [],
                Sessions = dto.Sessions ?? [],
                Bookings = dto.Bookings ?? [],
                Orders = dto.Orders ?? []
            };

            foreach (var u in dto.Users ?? [])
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
        catch (Exception ex)
        {
            _logger.Error(nameof(Load), ex);
            throw new InvalidOperationException($"Не удалось загрузить данные из '{_filePath}'. Подробности записаны в logs.txt.", ex);
        }
    }

    private ClubState SeedInitialData()
    {
        var state = new ClubState();
        string defaultPasswordHash = PasswordHasher.HashPassword("123");

        var admin = new Admin
        {
            FullName = "Администратор Клуба",
            Login = "admin",
            Password = defaultPasswordHash,
            Phone = "+375291112233"
        };
        var trainer = new Trainer
        {
            FullName = "Иван Петров",
            Login = "trainer",
            Password = defaultPasswordHash,
            Phone = "+375292223344",
            Specialization = "Силовой тренинг"
        };
        var client = new Client
        {
            FullName = "Анна Смирнова",
            Login = "client",
            Password = defaultPasswordHash,
            Phone = "+375293334455"
        };

        state.Users.AddRange([admin, trainer, client]);
        state.Catalog.AddRange(
        [
            new Product { Name = "Абонемент на 8 занятий", Type = ProductType.Membership, Price = 120m, StockQuantity = 999, SessionsCount = 8, ValidityDays = 30 },
            new Product { Name = "Безлимит на 30 дней", Type = ProductType.Membership, Price = 180m, StockQuantity = 999, SessionsCount = 30, ValidityDays = 30 },
            new Product { Name = "Персональная тренировка", Type = ProductType.PersonalTraining, Price = 45m, StockQuantity = 999, SessionsCount = 1, ValidityDays = 14 },
            new Product { Name = "Протеиновый батончик", Type = ProductType.Goods, Price = 6m, StockQuantity = 50 }
        ]);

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

    private sealed class FlatClubFileDto
    {
        public int SchemaVersion { get; set; } = 1;
        public List<FlatUserDto> Users { get; set; } = [];
        public List<Product> Catalog { get; set; } = [];
        public List<Membership> Memberships { get; set; } = [];
        public List<TrainingSession> Sessions { get; set; } = [];
        public List<Booking> Bookings { get; set; } = [];
        public List<Order> Orders { get; set; } = [];
    }

    private sealed class FlatUserDto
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