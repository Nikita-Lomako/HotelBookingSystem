namespace HotelsManager
{
    public class WeekendPriceStrategy : IPriceStrategy
    {
        private const decimal WeekendMultiplier = 1.3m; // Надбавка 30% за выходные

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            // TODO: Реализовать расчет с учетом надбавки за выходные
            if (days <= 0)
            {
                throw new ArgumentException("Количество дней должно быть больше нуля");
            }

            decimal totalPrice = 0;
            DateTime currentDate = checkInDate;

            for (int i = 0; i < days; i++)
            {
                bool isWeekend = currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday;
                totalPrice += isWeekend ? basePrice * WeekendMultiplier : basePrice;
                currentDate = currentDate.AddDays(1);
            }

            return totalPrice;
        }
    }
}
