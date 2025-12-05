using Microsoft.AspNetCore.Mvc;
using HotelsManager;

namespace HotelBookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly HotelManager _hotelManager;

        public StatisticsController(HotelManager hotelManager)
        {
            _hotelManager = hotelManager;
        }

        [HttpGet("rooms")]
        public IActionResult GetRoomStatistics()
        {
            try
            {
                var statistics = _hotelManager.GetRoomStatistics();
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("status")]
        public IActionResult GetHotelStatus()
        {
            try
            {
                var rooms = _hotelManager.GetAllRooms();
                var bookings = _hotelManager.GetBookings();

                var status = new
                {
                    TotalRooms = rooms.Count,
                    AvailableRooms = rooms.Count(r => r.IsAvailable),
                    OccupiedRooms = rooms.Count(r => !r.IsAvailable),
                    TotalBookings = bookings.Count,
                    ConfirmedBookings = bookings.Count(b => b.IsConfirmed && !b.IsCancelled),
                    CancelledBookings = bookings.Count(b => b.IsCancelled)
                };

                return Ok(status);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

