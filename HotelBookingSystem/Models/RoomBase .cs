namespace HotelsManager
{
    public abstract class RoomBase : IRoom
    {
        public string RoomNumber { get; protected set; }
        public abstract RoomType Type { get; }
        public abstract decimal BasePrice { get; }
        public abstract int Capacity { get; }
        public bool IsAvailable { get; set; } = true;

        public abstract string GetDescription();

        // TODO: Реализовать метод расчета стоимости
        public virtual decimal CalculateTotalPrice(int days)
        {
            if (days <= 0)
            {
                throw new ArgumentException("Количество дней должно быть больше нуля");
            }
            return BasePrice * days;
        }
    }
}
