namespace HotelsManager
{
    public class RegularPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            // TODO: Реализовать расчет по обычному тарифу
            if (days <= 0)
            {
                throw new ArgumentException("Количество дней должно быть больше нуля");
            }
            return basePrice * days;
        }
    }
}
