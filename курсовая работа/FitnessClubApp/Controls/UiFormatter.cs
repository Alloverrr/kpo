using FitnessClubApp.Enums;

namespace FitnessClubApp.Controls
{
    internal static class UiFormatter
    {
        public static string FormatUserRole(UserRole role) => role switch
        {
            UserRole.Client => "Клиент",
            UserRole.Trainer => "Тренер",
            UserRole.Admin => "Администратор",
            _ => role.ToString()
        };
        public static string FormatProductType(ProductType type) => type switch
        {
            ProductType.Membership => "Абонемент",
            ProductType.PersonalTraining => "Персональная тренировка",
            ProductType.Goods => "Товар",
            _ => type.ToString()
        };

        public static string FormatBookingStatus(BookingStatus status) => status switch
        {
            BookingStatus.Booked => "Записан",
            BookingStatus.Attended => "Посетил",
            BookingStatus.Missed => "Пропустил",
            BookingStatus.Cancelled => "Отменена",
            _ => status.ToString()
        };

        public static string FormatMembershipStatus(MembershipStatus status) => status switch
        {
            MembershipStatus.Active => "Активен",
            MembershipStatus.Expired => "Истёк",
            _ => status.ToString()
        };
    }
}