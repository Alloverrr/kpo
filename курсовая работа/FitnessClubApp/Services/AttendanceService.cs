using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class AttendanceService
{
    private readonly ClubState _state;
    private readonly AuthService _auth;

    public AttendanceService(ClubState state, AuthService auth)
    {
        _state = state;
        _auth = auth;
    }

    public void MarkAttendance(Booking b, bool attended)
    {
        _auth.EnsureRole(UserRole.Trainer, UserRole.Admin);

        var session = _state.Sessions.FirstOrDefault(s => s.Id == b.SessionId)
            ?? throw new InvalidOperationException("Тренировка не найдена.");

        if (_auth.CurrentUser is Trainer trainer && session.TrainerId != trainer.Id)
            throw new UnauthorizedAccessException("Тренер может отмечать посещения только на своих занятиях.");

        if (b.Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("Нельзя отметить посещение по отменённой записи.");

        if (session.StartTime > DateTime.Now)
            throw new InvalidOperationException("Отметить посещение можно только после начала тренировки.");

        b.MarkAttendance(attended);
    }

    public List<Booking> GetHistoryForClient(Guid clientId) =>
        _state.Bookings.Where(b => b.ClientId == clientId).OrderByDescending(b => b.BookedAt).ToList();
}