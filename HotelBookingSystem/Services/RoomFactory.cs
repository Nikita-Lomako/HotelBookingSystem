namespace HotelsManager
{
    public class RoomFactory
    {
        // TODO: Реализовать методы создания разных типов номеров
        public IRoom CreateStandardRoom(string roomNumber)
        {
            return new StandardRoom(roomNumber);
        }

        // TODO: Реализовать методы создания разных типов номеров
        public IRoom CreateDeluxeRoom(string roomNumber)
        {
            return new DeluxeRoom(roomNumber);
        }

        public IRoom CreateSuite(string roomNumber)
        {
            return new Suite(roomNumber);
        }

        public IRoom CreateFamilyRoom(string roomNumber)
        {
            return new FamilyRoom(roomNumber);
        }

        public IRoom CreateRoom(RoomType roomType, string roomNumber)
        {
            return roomType switch
            {
                RoomType.Standard => CreateStandardRoom(roomNumber),
                RoomType.Deluxe => CreateDeluxeRoom(roomNumber),
                RoomType.Suite => CreateSuite(roomNumber),
                RoomType.Family => CreateFamilyRoom(roomNumber),
                _ => throw new ArgumentException($"Неизвестный тип номера: {roomType}")
            };
        }
    }
}
