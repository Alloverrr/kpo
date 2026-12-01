using FitnessClubApp.Enums;
using FitnessClubApp.Storage;

namespace FitnessClubApp.Services;

public class ReportService
{
    private readonly ClubState _state;
    private readonly AuthService _auth;

    public ReportService(ClubState state, AuthService auth)
    {
        _state = state;
        _auth = auth;
    }

    public decimal GetTotalRevenue()
    {
        _auth.EnsureRole(UserRole.Admin);
        return _state.Orders.Where(o => o.IsPaid).Sum(o => o.TotalAmount);
    }

    public int GetTotalAttendanceCount()
    {
        _auth.EnsureRole(UserRole.Admin);
        return _state.Bookings.Count(b => b.Status == BookingStatus.Attended);
    }
}