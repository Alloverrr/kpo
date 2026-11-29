using FitnessClubApp.Enums;

namespace FitnessClubApp.Models;

public class Admin : User
{
    public override UserRole Role => UserRole.Admin;
}