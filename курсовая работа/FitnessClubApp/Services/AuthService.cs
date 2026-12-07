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
            Password = password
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

    public bool ChangePassword(string oldPassword, string newPassword)
    {
        if (CurrentUser == null || !CurrentUser.CheckPassword(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
            return false;

        CurrentUser.Password = newPassword;
        return true;
    }
}