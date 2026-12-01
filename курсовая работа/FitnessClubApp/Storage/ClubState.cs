using FitnessClubApp.Models;

namespace FitnessClubApp.Storage;

public class ClubState
{
    public List<User> Users { get; set; } = new();
    public List<Product> Catalog { get; set; } = new();
    public List<Membership> Memberships { get; set; } = new();
    public List<TrainingSession> Sessions { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}