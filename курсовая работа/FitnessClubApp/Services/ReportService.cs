using FitnessClubApp.Enums;
using FitnessClubApp.Models;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class ReportService
{
    private readonly ClubState _state;
    private readonly AuthService _auth;

    public ReportService(ClubState state, AuthService auth)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _auth = auth ?? throw new ArgumentNullException(nameof(auth));
    }

    public decimal GetTotalRevenue()
    {
        _auth.EnsureRole(UserRole.Admin);
        return _state.Orders.Where(o => o.IsPaid).Sum(o => o.TotalAmount);
    }

    public decimal GetRevenueForPeriod(DateTime from, DateTime to)
    {
        _auth.EnsureRole(UserRole.Admin);
        ValidatePeriod(from, to);

        DateTime start = from.Date;
        DateTime end = to.Date.AddDays(1).AddTicks(-1);

        return _state.Orders
            .Where(o => o.IsPaid && o.CreatedAt >= start && o.CreatedAt <= end)
            .Sum(o => o.TotalAmount);
    }

    public List<Order> GetPaidOrdersForPeriod(DateTime from, DateTime to)
    {
        _auth.EnsureRole(UserRole.Admin);
        ValidatePeriod(from, to);

        DateTime start = from.Date;
        DateTime end = to.Date.AddDays(1).AddTicks(-1);

        return _state.Orders
            .Where(o => o.IsPaid && o.CreatedAt >= start && o.CreatedAt <= end)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();
    }

    public int GetTotalAttendanceCount()
    {
        _auth.EnsureRole(UserRole.Admin);
        return _state.Bookings.Count(b => b.Status == BookingStatus.Attended);
    }

    public int GetAttendanceCountForPeriod(DateTime from, DateTime to)
    {
        _auth.EnsureRole(UserRole.Admin);
        ValidatePeriod(from, to);

        DateTime start = from.Date;
        DateTime end = to.Date.AddDays(1).AddTicks(-1);

        return _state.Bookings.Count(b =>
        {
            if (b.Status != BookingStatus.Attended) return false;
            var session = _state.Sessions.FirstOrDefault(s => s.Id == b.SessionId);
            DateTime eventDate = session?.StartTime ?? b.BookedAt;
            return eventDate >= start && eventDate <= end;
        });
    }

    private static void ValidatePeriod(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            throw new ArgumentException("Дата начала периода не может быть позже даты окончания.");
    }
}