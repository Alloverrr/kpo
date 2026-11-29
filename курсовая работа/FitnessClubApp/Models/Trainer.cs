using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Trainer : User
{
    public override UserRole Role => UserRole.Trainer;
    public string Specialization { get; set; } = string.Empty;
}