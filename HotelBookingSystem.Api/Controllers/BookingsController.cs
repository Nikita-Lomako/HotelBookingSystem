using Microsoft.AspNetCore.Mvc;
using HotelsManager;
using HotelBookingSystem.Api.DTOs;
using HotelBookingSystem.Data;

namespace HotelBookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly HotelManager _hotelManager;
        private readonly JsonStorage _jsonStorage;

        public BookingsController(HotelManager hotelManager, JsonStorage jsonStorage)
        {
            _hotelManager = hotelManager;
            _jsonStorage = jsonStorage;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            try
            {
                var bookings = _hotelManager.GetBookings();
                var bookingDtos = bookings.Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    RoomNumber = b.Room.RoomNumber,
                    RoomType = b.Room.Type,
                    GuestName = b.GuestName,
                    GuestEmail = b.GuestEmail,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    TotalPrice = b.TotalPrice,
                    IsConfirmed = b.IsConfirmed,
                    IsCancelled = b.IsCancelled
                }).ToList();

                return Ok(bookingDtos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{bookingId}")]
        public IActionResult GetBooking(string bookingId)
        {
            try
            {
                var booking = _hotelManager.GetBooking(bookingId);
                if (booking == null)
                {
                    return NotFound(new { error = $"Бронирование {bookingId} не найдено" });
                }

                var bookingDto = new BookingDto
                {
                    BookingId = booking.BookingId,
                    RoomNumber = booking.Room.RoomNumber,
                    RoomType = booking.Room.Type,
                    GuestName = booking.GuestName,
                    GuestEmail = booking.GuestEmail,
                    CheckIn = booking.CheckIn,
                    CheckOut = booking.CheckOut,
                    TotalPrice = booking.TotalPrice,
                    IsConfirmed = booking.IsConfirmed,
                    IsCancelled = booking.IsCancelled
                };

                return Ok(bookingDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult CreateBooking([FromBody] CreateBookingDto dto)
        {
            try
            {
                IPriceStrategy priceStrategy = dto.PriceStrategy switch
                {
                    "Weekend" => new WeekendPriceStrategy(),
                    "Seasonal" => new SeasonalPriceStrategy(),
                    _ => new RegularPriceStrategy()
                };

                var booking = _hotelManager.CreateBooking(
                    dto.RoomNumber,
                    dto.GuestName,
                    dto.GuestEmail,
                    dto.CheckIn,
                    dto.CheckOut,
                    priceStrategy
                );

                _jsonStorage.SaveBookings(_hotelManager.GetBookings());

                var bookingDto = new BookingDto
                {
                    BookingId = booking.BookingId,
                    RoomNumber = booking.Room.RoomNumber,
                    RoomType = booking.Room.Type,
                    GuestName = booking.GuestName,
                    GuestEmail = booking.GuestEmail,
                    CheckIn = booking.CheckIn,
                    CheckOut = booking.CheckOut,
                    TotalPrice = booking.TotalPrice,
                    IsConfirmed = booking.IsConfirmed,
                    IsCancelled = booking.IsCancelled
                };

                return CreatedAtAction(nameof(GetBooking), new { bookingId = booking.BookingId }, bookingDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{bookingId}/confirm")]
        public IActionResult ConfirmBooking(string bookingId)
        {
            try
            {
                var booking = _hotelManager.GetBooking(bookingId);
                if (booking == null)
                {
                    return NotFound(new { error = $"Бронирование {bookingId} не найдено" });
                }

                booking.Confirm();
                _jsonStorage.SaveBookings(_hotelManager.GetBookings());

                return Ok(new { message = "Бронирование подтверждено" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("{bookingId}/cancel")]
        public IActionResult CancelBooking(string bookingId)
        {
            try
            {
                var booking = _hotelManager.GetBooking(bookingId);
                if (booking == null)
                {
                    return NotFound(new { error = $"Бронирование {bookingId} не найдено" });
                }

                booking.Cancel();
                _jsonStorage.SaveBookings(_hotelManager.GetBookings());

                return Ok(new { message = "Бронирование отменено" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

