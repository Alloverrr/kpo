using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Booking
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientId { get; set; }
    public Guid SessionId { get; set; }
    public Guid? MembershipId { get; set; }
    public DateTime BookedAt { get; set; } = DateTime.Now;
    public BookingStatus Status { get; set; } = BookingStatus.Booked;

    public void Cancel()
    {
        if (Status == BookingStatus.Booked)
            Status = BookingStatus.Cancelled;
    }

    public void MarkAttendance(bool attended)
    {
        Status = attended ? BookingStatus.Attended : BookingStatus.Missed;
    }
}