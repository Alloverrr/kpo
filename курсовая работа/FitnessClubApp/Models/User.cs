using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public abstract class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public abstract UserRole Role { get; }

    public bool CheckPassword(string password) =>
     Services.PasswordHasher.VerifyPassword(password, Password);
}