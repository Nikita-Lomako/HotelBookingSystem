namespace HotelsManager
{
    public class SeasonalPriceStrategy : IPriceStrategy
    {
        private const decimal HighSeasonMultiplier = 1.5m; // Летний сезон (июнь-август)
        private const decimal LowSeasonMultiplier = 0.8m;  // Низкий сезон (ноябрь-февраль)
        private const decimal RegularMultiplier = 1.0m;    // Обычный сезон

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            // TODO: Реализовать расчет с учетом сезонного коэффициента
            if (days <= 0)
            {
                throw new ArgumentException("Количество дней должно быть больше нуля");
            }

            int month = checkInDate.Month;
            decimal multiplier = month switch
            {
                6 or 7 or 8 => HighSeasonMultiplier,      // Лето
                11 or 12 or 1 or 2 => LowSeasonMultiplier, // Зима
                _ => RegularMultiplier                     // Весна/Осень
            };

            return basePrice * days * multiplier;
        }
    }
}
