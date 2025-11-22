namespace HotelsManager
{
    public interface IPriceStrategy
    {
        decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate);
    }
}
