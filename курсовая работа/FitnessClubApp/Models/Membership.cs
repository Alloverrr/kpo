using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Membership
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public bool IsPersonal { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int RemainingSessions { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Active;

    public bool IsActive(DateTime now) =>
        Status == MembershipStatus.Active && now.Date <= EndDate.Date && RemainingSessions > 0;
    public MembershipStatus GetStatus(DateTime now) =>
    Status == MembershipStatus.Active && (now.Date > EndDate.Date || RemainingSessions <= 0)
        ? MembershipStatus.Expired
        : Status;
    public bool UseSession()
    {
        if (!IsActive(DateTime.Now)) return false;
        RemainingSessions--;
        if (RemainingSessions == 0)
            Status = MembershipStatus.Expired;
        return true;
    }

    public void Freeze()
    {
        if (Status == MembershipStatus.Active)
            Status = MembershipStatus.Frozen;
    }

    public void Extend(int days, int extraSessions)
    {
        EndDate = EndDate.AddDays(days);
        RemainingSessions += extraSessions;
        if (Status == MembershipStatus.Expired && RemainingSessions > 0)
            Status = MembershipStatus.Active;
    }
}