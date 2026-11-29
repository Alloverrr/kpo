namespace FitnessClubApp.Enums;

public enum UserRole
{
    Client,
    Trainer,
    Admin
}

public enum ProductType
{
    Membership,       // Абонемент
    PersonalTraining, // Пакет персональных тренировок
    Service,          // Разовая услуга
    Goods             // Товар со склада
}

public enum MembershipStatus
{
    Active,
    Frozen,
    Expired
}

public enum BookingStatus
{
    Booked,
    Attended,
    Missed,
    Cancelled
}