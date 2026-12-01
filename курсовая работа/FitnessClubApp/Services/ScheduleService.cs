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
        _state = state;
        _auth = auth;
    }

    public void AddSession(TrainingSession s)
    {
        _auth.EnsureRole(UserRole.Admin);

        if (s.MaxParticipants <= 0)
            throw new InvalidOperationException("Вместимость зала должна быть больше 0.");

        _state.Sessions.Add(s);
    }

    public int GetFreeSpots(TrainingSession s)
    {
        int activeCount = _state.Bookings.Count(b =>
            b.SessionId == s.Id && b.Status != BookingStatus.Cancelled);
        return Math.Max(0, s.MaxParticipants - activeCount);
    }

    public Booking BookSession(Client c, TrainingSession s)
    {
        _auth.EnsureRole(UserRole.Client, UserRole.Admin);

        if (GetFreeSpots(s) <= 0)
            throw new InvalidOperationException("Свободных мест на тренировку нет.");

        bool alreadyBooked = _state.Bookings.Any(b =>
            b.ClientId == c.Id && b.SessionId == s.Id && b.Status == BookingStatus.Booked);
        if (alreadyBooked)
            throw new InvalidOperationException("Клиент уже записан на эту тренировку.");

        var activeMembership = _state.Memberships
            .FirstOrDefault(m => m.ClientId == c.Id && m.IsActive(DateTime.Now));

        if (activeMembership == null || !activeMembership.UseSession())
            throw new InvalidOperationException("Нет активного абонемента с доступными посещениями.");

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
        _auth.EnsureRole(UserRole.Client, UserRole.Admin);

        if (b.Status != BookingStatus.Booked) return;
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
}