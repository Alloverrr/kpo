using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class AuthService
{
    private readonly ClubState _state;
    public User? CurrentUser { get; private set; }

    public AuthService(ClubState state) => _state = state;

    public User? Login(string login, string password)
    {
        var user = _state.Users.FirstOrDefault(u =>
            u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) && u.CheckPassword(password));
        CurrentUser = user;
        return user;
    }

    public Client RegisterClient(string login, string password, string fullName, string phone)
    {
        if (string.IsNullOrWhiteSpace(login))
            throw new ArgumentException("Укажите логин.", nameof(login));

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Укажите пароль.", nameof(password));

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Укажите ФИО.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Укажите телефон.", nameof(phone));

        string normalizedLogin = login.Trim();
        bool exists = _state.Users.Any(u =>
            u.Login.Equals(normalizedLogin, StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new InvalidOperationException("Пользователь с таким логином уже существует.");

        var client = new Client
        {
            Login = normalizedLogin,
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Password = PasswordHasher.HashPassword(password)
        };

        _state.Users.Add(client);
        CurrentUser = client;
        return client;
    }

    public void Logout() => CurrentUser = null;

    public void EnsureRole(params UserRole[] allowedRoles)
    {
        if (CurrentUser == null || !allowedRoles.Contains(CurrentUser.Role))
            throw new UnauthorizedAccessException("Недостаточно прав для выполнения операции.");
    }

    public void UpdateProfile(string fullName, string phone)
    {
        if (CurrentUser == null)
            throw new InvalidOperationException("Пользователь не авторизован.");

        string cleanName = fullName.Trim();
        string cleanPhone = phone.Trim();

        if (string.IsNullOrWhiteSpace(cleanName))
            throw new ArgumentException("Укажите ФИО.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(cleanPhone))
            throw new ArgumentException("Укажите телефон.", nameof(phone));

        CurrentUser.FullName = cleanName;
        CurrentUser.Phone = cleanPhone;
    }

    public void ChangePassword(string currentPassword, string newPassword)
    {
        if (CurrentUser == null)
            throw new InvalidOperationException("Пользователь не авторизован.");

        if (string.IsNullOrEmpty(currentPassword) || !CurrentUser.CheckPassword(currentPassword))
            throw new UnauthorizedAccessException("Текущий пароль указан неверно.");

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 4)
            throw new ArgumentException("Новый пароль должен содержать минимум 4 символа.", nameof(newPassword));

        if (CurrentUser.CheckPassword(newPassword))
            throw new ArgumentException("Новый пароль должен отличаться от текущего.", nameof(newPassword));

        CurrentUser.Password = PasswordHasher.HashPassword(newPassword);
        Logout();
    }

}