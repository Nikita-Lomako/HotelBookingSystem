# Система бронирования отелей

Полнофункциональная система бронирования отелей, разработанная на C# ASP.NET Core и React.

## Структура проекта

```
HotelBookingSystem/
├── HotelBookingSystem/          # Основной проект с бизнес-логикой
│   ├── Models/                  # Модели данных (Booking, Room, etc.)
│   ├── Services/                 # Сервисы (HotelManager, RoomFactory)
│   ├── Strategies/               # Стратегии ценообразования (Pattern: Strategy)
│   ├── Notifications/            # Система уведомлений (Pattern: Observer)
│   └── Data/                     # JSON хранилище
├── HotelBookingSystem.Api/      # ASP.NET Core Web API
│   ├── Controllers/              # API контроллеры
│   └── DTOs/                     # Data Transfer Objects
└── hotelbookingsystem.ui/        # React Frontend
    └── src/
        ├── components/           # React компоненты
        └── services/             # API клиент
```

## Технологии

### Backend
- C# .NET 9.0
- ASP.NET Core Web API
- JSON сериализация/десериализация для хранения данных

### Frontend
- React 19
- Vite
- Bootstrap 5
- Axios

## Паттерны проектирования

1. **Factory Pattern** - `RoomFactory` для создания различных типов номеров
2. **Strategy Pattern** - `IPriceStrategy` для различных стратегий ценообразования
3. **Observer Pattern** - `NotificationManager` для системы уведомлений

## Функциональность

### Backend
- ✅ Разные типы номеров (Standard, Deluxe, Suite, Family)
- ✅ Система скидок и расчет стоимости (Regular, Weekend, Seasonal стратегии)
- ✅ Уведомления о бронированиях (Email, SMS, Push)
- ✅ Поиск доступных номеров по критериям
- ✅ JSON хранилище для данных
- ✅ RESTful API

### Frontend
- ✅ Поиск номеров по датам, типу, вместимости
- ✅ Просмотр информации о номерах
- ✅ Создание бронирований
- ✅ Подтверждение и отмена бронирований
- ✅ Просмотр статистики отеля
- ✅ Адаптивный дизайн

## Запуск проекта

### 1. Backend (ASP.NET Core API)

```bash
cd HotelBookingSystem.Api
dotnet restore
dotnet run
```

API будет доступен по адресу: `https://localhost:7000` или `http://localhost:5000`

Swagger UI: `https://localhost:7000/swagger`

### 2. Frontend (React)

```bash
cd hotelbookingsystem.ui
npm install
npm run dev
```

Frontend будет доступен по адресу: `http://localhost:3000`

## Настройка

### Изменение URL API

В файле `hotelbookingsystem.ui/src/services/api.js` измените:

```javascript
const API_BASE_URL = 'https://localhost:7000/api';
```

Или создайте файл `.env` в `hotelbookingsystem.ui/`:

```
VITE_API_URL=https://localhost:7000/api
```

### Настройка CORS

CORS уже настроен в `HotelBookingSystem.Api/Program.cs` для портов 3000 и 5173.

## Структура данных

Данные хранятся в JSON файлах в папке `Data/`:
- `rooms.json` - список номеров
- `bookings.json` - список бронирований

## API Endpoints

### Rooms
- `GET /api/rooms` - Получить все доступные номера
- `GET /api/rooms?checkIn=...&checkOut=...&roomType=...&minCapacity=...` - Поиск номеров
- `GET /api/rooms/{roomNumber}` - Получить номер по номеру
- `POST /api/rooms` - Создать новый номер

### Bookings
- `GET /api/bookings` - Получить все бронирования
- `GET /api/bookings/{bookingId}` - Получить бронирование по ID
- `POST /api/bookings` - Создать бронирование
- `POST /api/bookings/{bookingId}/confirm` - Подтвердить бронирование
- `POST /api/bookings/{bookingId}/cancel` - Отменить бронирование

### Statistics
- `GET /api/statistics/rooms` - Статистика по типам номеров
- `GET /api/statistics/status` - Общий статус отеля

## Типы номеров

- **Standard** - Стандартный номер (2500₽/ночь, 2 чел.)
- **Deluxe** - Делюкс номер (4500₽/ночь, 3 чел.)
- **Suite** - Люкс номер (7500₽/ночь, 4 чел.)
- **Family** - Семейный номер (5500₽/ночь, 5 чел.)

## Стратегии ценообразования

- **Regular** - Обычный тариф (базовая цена × дни)
- **Weekend** - Выходной тариф (+30% за выходные дни)
- **Seasonal** - Сезонный тариф (×1.5 лето, ×0.8 зима, ×1.0 остальное)

## Разработчики

Проект выполнен в рамках лабораторной работы №3 по дисциплине "Объектно-ориентированное программирование".

