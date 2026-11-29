namespace FitnessClubApp.Models;

public class TrainingSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TrainerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public bool IsPersonal { get; set; }
    public int MaxParticipants { get; set; } = 15;
}