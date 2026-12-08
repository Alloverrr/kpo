using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class ScheduleService
{
    private readonly ClubState _state;
    private readonly AuthService _auth;

    public ScheduleService(ClubState state, AuthService auth)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
    }

    public void AddSession(TrainingSession s)
    {
        ArgumentNullException.ThrowIfNull(s);
        _auth.EnsureRole(UserRole.Admin);

        ValidateSession(s);

        _state.Sessions.Add(s);
    }
    public void DeleteSession(TrainingSession s)
    {
        ArgumentNullException.ThrowIfNull(s);
        _auth.EnsureRole(UserRole.Admin);

        if (s.StartTime <= DateTime.Now)
            throw new InvalidOperationException("Нельзя удалить начавшуюся или прошедшую тренировку.");

        foreach (var b in GetSessionBookings(s.Id).Where(b => b.Status == BookingStatus.Booked))
        {
            var membership = _state.Memberships.FirstOrDefault(m => m.Id == b.MembershipId);
            membership?.Extend(0, 1);
        }

        _state.Bookings.RemoveAll(b => b.SessionId == s.Id);
        _state.Sessions.Remove(s);
    }
    public int GetFreeSpots(TrainingSession s)
    {
        ArgumentNullException.ThrowIfNull(s);

        int activeCount = _state.Bookings.Count(b =>
            b.SessionId == s.Id && b.Status != BookingStatus.Cancelled);
        return Math.Max(0, s.MaxParticipants - activeCount);
    }

    public Booking BookSession(Client c, TrainingSession s)
    {
        ArgumentNullException.ThrowIfNull(c);
        ArgumentNullException.ThrowIfNull(s);
        _auth.EnsureRole(UserRole.Client, UserRole.Admin);

        if (s.StartTime <= DateTime.Now)
            throw new InvalidOperationException("Нельзя записаться на уже прошедшую или начавшуюся тренировку.");

        if (GetFreeSpots(s) <= 0)
            throw new InvalidOperationException("Свободных мест на тренировку нет.");

        bool alreadyBooked = _state.Bookings.Any(b =>
            b.ClientId == c.Id && b.SessionId == s.Id && b.Status == BookingStatus.Booked);
        if (alreadyBooked)
            throw new InvalidOperationException("Клиент уже записан на эту тренировку.");

        var activeMembership = _state.Memberships.FirstOrDefault(m =>
    m.ClientId == c.Id && m.IsPersonal == s.IsPersonal && m.IsActive(DateTime.Now));

        if (activeMembership == null || !activeMembership.UseSession())
            throw new InvalidOperationException(s.IsPersonal
                ? "Для записи купите персональную тренировку в магазине."
                : "Нет активного абонемента с доступными посещениями.");

        var booking = new Booking
        {
            ClientId = c.Id,
            SessionId = s.Id,
            MembershipId = activeMembership.Id,
            BookedAt = DateTime.Now,
            Status = BookingStatus.Booked
        };

        _state.Bookings.Add(booking);
        return booking;
    }

    public void CancelBooking(Booking b)
    {
        ArgumentNullException.ThrowIfNull(b);
        _auth.EnsureRole(UserRole.Client, UserRole.Admin);

        if (b.Status != BookingStatus.Booked) return;

        var session = _state.Sessions.FirstOrDefault(s => s.Id == b.SessionId);
        if (session != null && session.StartTime <= DateTime.Now)
            throw new InvalidOperationException("Нельзя отменить уже прошедшую или начавшуюся тренировку.");

        b.Cancel();

        if (b.MembershipId.HasValue)
        {
            var membership = _state.Memberships.FirstOrDefault(m => m.Id == b.MembershipId.Value);
            membership?.Extend(0, 1);
        }
    }

    public List<Booking> GetClientBookings(Guid clientId) =>
        _state.Bookings.Where(b => b.ClientId == clientId).ToList();

    public List<Booking> GetSessionBookings(Guid sessionId) =>
        _state.Bookings.Where(b => b.SessionId == sessionId && b.Status != BookingStatus.Cancelled).ToList();

    private static void ValidateSession(TrainingSession s)
    {
        if (string.IsNullOrWhiteSpace(s.Title))
            throw new ArgumentException("Название тренировки не может быть пустым.", nameof(s));

        if (string.IsNullOrWhiteSpace(s.HallName))
            throw new ArgumentException("Название зала не может быть пустым.", nameof(s));

        if (s.StartTime < DateTime.Now.AddMinutes(-1))
            throw new ArgumentException("Дата и время тренировки не могут быть в прошлом.", nameof(s));

        if (s.MaxParticipants <= 0)
            throw new ArgumentOutOfRangeException(nameof(s.MaxParticipants), "Вместимость зала должна быть больше 0.");

        if (s.DurationMinutes <= 0)
            throw new ArgumentOutOfRangeException(nameof(s.DurationMinutes), "Длительность тренировки должна быть больше 0.");
    }
}