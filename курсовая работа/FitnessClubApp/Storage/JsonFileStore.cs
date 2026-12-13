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

    private ClubState SeedInitialData() => new ClubState();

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