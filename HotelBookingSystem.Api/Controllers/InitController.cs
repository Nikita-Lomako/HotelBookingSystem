using Microsoft.AspNetCore.Mvc;
using HotelsManager;
using HotelBookingSystem.Api.DTOs;
using HotelBookingSystem.Data;

namespace HotelBookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InitController : ControllerBase
    {
        private readonly HotelManager _hotelManager;
        private readonly JsonStorage _jsonStorage;
        private readonly RoomFactory _roomFactory;

        public InitController(HotelManager hotelManager, JsonStorage jsonStorage, RoomFactory roomFactory)
        {
            _hotelManager = hotelManager;
            _jsonStorage = jsonStorage;
            _roomFactory = roomFactory;
        }

        [HttpPost("rooms")]
        public IActionResult InitializeRooms()
        {
            try
            {
                var existingRooms = _hotelManager.GetAllRooms();
                if (existingRooms.Count > 0)
                {
                    return Ok(new { message = $"В системе уже есть {existingRooms.Count} номеров" });
                }

                // Создаем начальные номера
                var rooms = new List<IRoom>
                {
                    _roomFactory.CreateStandardRoom("101"),
                    _roomFactory.CreateStandardRoom("102"),
                    _roomFactory.CreateStandardRoom("103"),
                    _roomFactory.CreateDeluxeRoom("201"),
                    _roomFactory.CreateDeluxeRoom("202"),
                    _roomFactory.CreateSuite("301"),
                    _roomFactory.CreateFamilyRoom("401"),
                    _roomFactory.CreateFamilyRoom("402")
                };

                foreach (var room in rooms)
                {
                    _hotelManager.AddRoom(room);
                }

                _jsonStorage.SaveRooms(_hotelManager.GetAllRooms());

                return Ok(new { message = $"Создано {rooms.Count} номеров", count = rooms.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

