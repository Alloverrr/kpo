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