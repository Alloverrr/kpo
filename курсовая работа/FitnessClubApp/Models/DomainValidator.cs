using System;

namespace FitnessClubApp.Models
{
    public static class DomainValidator
    {
        public static void ValidateProduct(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);

            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("Название товара или услуги не может быть пустым.", nameof(product));

            if (product.Price < 0)
                throw new ArgumentOutOfRangeException(nameof(product.Price), "Цена не может быть отрицательной.");

            if (product.StockQuantity < 0)
                throw new ArgumentOutOfRangeException(nameof(product.StockQuantity), "Остаток не может быть отрицательным.");

            if (product.SessionsCount < 0)
                throw new ArgumentOutOfRangeException(nameof(product.SessionsCount), "Количество занятий не может быть отрицательным.");

            if (product.ValidityDays < 0)
                throw new ArgumentOutOfRangeException(nameof(product.ValidityDays), "Срок действия не может быть отрицательным.");
        }

        public static void ValidateMembershipDates(DateTime startDate, DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
                throw new ArgumentException("Дата окончания абонемента не может быть раньше даты начала.");
        }

        public static void ValidateTrainingSession(TrainingSession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            if (string.IsNullOrWhiteSpace(session.Title))
                throw new ArgumentException("Название тренировки не может быть пустым.", nameof(session));

            if (string.IsNullOrWhiteSpace(session.HallName))
                throw new ArgumentException("Название зала не может быть пустым.", nameof(session));

            if (session.StartTime < DateTime.Now.AddMinutes(-1))
                throw new ArgumentException("Дата и время тренировки не могут быть в прошлом.", nameof(session));

            if (session.MaxParticipants <= 0)
                throw new ArgumentOutOfRangeException(nameof(session.MaxParticipants), "Количество мест должно быть больше нуля.");

            if (session.DurationMinutes <= 0)
                throw new ArgumentOutOfRangeException(nameof(session.DurationMinutes), "Длительность тренировки должна быть больше нуля.");
        }
    }
}