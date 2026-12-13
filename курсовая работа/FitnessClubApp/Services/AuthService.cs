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
        var client = new Client();
        FillNewUser(client, login, password, fullName, phone);   // все проверки и хеш пароля внутри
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

    public bool HasAdmin() => _state.Users.Any(u => u.Role == UserRole.Admin);

    public Admin CreateFirstAdmin(string login, string password, string fullName, string phone)
    {
        if (HasAdmin())
            throw new InvalidOperationException("Администратор уже создан.");

        var admin = new Admin();
        FillNewUser(admin, login, password, fullName, phone);
        _state.Users.Add(admin);
        return admin;
    }

    public Trainer RegisterTrainer(string login, string password, string fullName,
                                   string phone, string specialization)
    {
        EnsureRole(UserRole.Admin);

        var trainer = new Trainer { Specialization = (specialization ?? string.Empty).Trim() };
        FillNewUser(trainer, login, password, fullName, phone);
        _state.Users.Add(trainer);
        return trainer;
    }
    public void UpdateTrainer(Trainer trainer, string fullName, string phone,
                          string specialization, string? newPassword)
    {
        EnsureRole(UserRole.Admin);
        ArgumentNullException.ThrowIfNull(trainer);

        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Укажите ФИО.");
        if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Укажите телефон.");

        if (!string.IsNullOrEmpty(newPassword))
        {
            if (newPassword.Length < 4)
                throw new ArgumentException("Пароль должен содержать минимум 4 символа.");
            trainer.Password = PasswordHasher.HashPassword(newPassword);
        }

        trainer.FullName = fullName.Trim();
        trainer.Phone = phone.Trim();
        trainer.Specialization = (specialization ?? string.Empty).Trim();
    }

    public void DeleteTrainer(Trainer trainer)
    {
        EnsureRole(UserRole.Admin);
        ArgumentNullException.ThrowIfNull(trainer);

        bool hasFutureSessions = _state.Sessions.Any(s =>
            s.TrainerId == trainer.Id && s.StartTime > DateTime.Now);
        if (hasFutureSessions)
            throw new InvalidOperationException(
                "У тренера есть предстоящие занятия. Сначала удалите их или назначьте другого тренера.");

        _state.Users.Remove(trainer);
    }
    private void FillNewUser(User user, string login, string password, string fullName, string phone)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Укажите логин.");
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Укажите ФИО.");
        if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Укажите телефон.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            throw new ArgumentException("Пароль должен содержать минимум 4 символа.");

        string normalizedLogin = login.Trim();
        if (_state.Users.Any(u => u.Login.Equals(normalizedLogin, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Пользователь с таким логином уже существует.");

        user.Login = normalizedLogin;
        user.FullName = fullName.Trim();
        user.Phone = phone.Trim();
        user.Password = PasswordHasher.HashPassword(password);
    }

}