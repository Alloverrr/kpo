using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Client : User
{
    public override UserRole Role => UserRole.Client;
}