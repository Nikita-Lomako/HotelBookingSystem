using HotelsManager;
using HotelBookingSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS для React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Регистрация сервисов
builder.Services.AddSingleton<NotificationManager>(sp =>
{
    var notificationManager = new NotificationManager();
    notificationManager.AddNotification(new EmailNotification());
    notificationManager.AddNotification(new SMSNotification());
    notificationManager.AddNotification(new PushNotification());
    return notificationManager;
});

builder.Services.AddSingleton<RoomFactory>();
builder.Services.AddSingleton<JsonStorage>();
builder.Services.AddSingleton<HotelManager>(sp =>
{
    var notificationManager = sp.GetRequiredService<NotificationManager>();
    var hotelManager = new HotelManager(notificationManager);
    var jsonStorage = sp.GetRequiredService<JsonStorage>();
    var roomFactory = sp.GetRequiredService<RoomFactory>();

    // Загрузка данных из JSON
    var rooms = jsonStorage.LoadRooms(roomFactory);
    
    // Если нет данных, создаем начальные номера
    if (rooms.Count == 0)
    {
        rooms = new List<IRoom>
        {
            roomFactory.CreateStandardRoom("101"),
            roomFactory.CreateStandardRoom("102"),
            roomFactory.CreateStandardRoom("103"),
            roomFactory.CreateDeluxeRoom("201"),
            roomFactory.CreateDeluxeRoom("202"),
            roomFactory.CreateSuite("301"),
            roomFactory.CreateFamilyRoom("401"),
            roomFactory.CreateFamilyRoom("402")
        };
        
        foreach (var room in rooms)
        {
            hotelManager.AddRoom(room);
        }
        
        jsonStorage.SaveRooms(rooms);
    }
    else
    {
        foreach (var room in rooms)
        {
            hotelManager.AddRoom(room);
        }
    }

    // Загрузка бронирований (нужно будет восстановить из JSON)
    var bookingData = jsonStorage.LoadBookings();
    // Восстановление бронирований можно реализовать позже

    return hotelManager;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
