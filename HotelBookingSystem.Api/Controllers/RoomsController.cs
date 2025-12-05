using Microsoft.AspNetCore.Mvc;
using HotelsManager;
using HotelBookingSystem.Api.DTOs;
using HotelBookingSystem.Data;

namespace HotelBookingSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly HotelManager _hotelManager;
        private readonly JsonStorage _jsonStorage;
        private readonly RoomFactory _roomFactory;

        public RoomsController(HotelManager hotelManager, JsonStorage jsonStorage, RoomFactory roomFactory)
        {
            _hotelManager = hotelManager;
            _jsonStorage = jsonStorage;
            _roomFactory = roomFactory;
        }

        [HttpGet]
        public IActionResult GetRooms([FromQuery] SearchRoomsDto? searchDto = null)
        {
            try
            {
                List<IRoom> rooms;

                if (searchDto != null && searchDto.CheckIn.HasValue && searchDto.CheckOut.HasValue)
                {
                    rooms = _hotelManager.FindAvailableRooms(
                        searchDto.CheckIn.Value,
                        searchDto.CheckOut.Value,
                        searchDto.RoomType,
                        searchDto.MinCapacity
                    );
                }
                else if (searchDto?.RoomType.HasValue == true)
                {
                    rooms = _hotelManager.FindAvailableRooms(searchDto.RoomType.Value);
                }
                else
                {
                    rooms = _hotelManager.FindAvailableRooms();
                }

                var roomDtos = rooms.Select(r => new RoomDto
                {
                    RoomNumber = r.RoomNumber,
                    Type = r.Type,
                    BasePrice = r.BasePrice,
                    Capacity = r.Capacity,
                    IsAvailable = r.IsAvailable,
                    Description = r.GetDescription()
                }).ToList();

                return Ok(roomDtos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{roomNumber}")]
        public IActionResult GetRoom(string roomNumber)
        {
            var allRooms = _hotelManager.GetAllRooms();
            var room = allRooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

            if (room == null)
            {
                return NotFound(new { error = $"Номер {roomNumber} не найден" });
            }

            var roomDto = new RoomDto
            {
                RoomNumber = room.RoomNumber,
                Type = room.Type,
                BasePrice = room.BasePrice,
                Capacity = room.Capacity,
                IsAvailable = room.IsAvailable,
                Description = room.GetDescription()
            };

            return Ok(roomDto);
        }

        [HttpPost]
        public IActionResult CreateRoom([FromBody] CreateRoomDto dto)
        {
            try
            {
                var room = _roomFactory.CreateRoom(dto.Type, dto.RoomNumber);
                _hotelManager.AddRoom(room);
                _jsonStorage.SaveRooms(_hotelManager.FindAvailableRooms());

                var roomDto = new RoomDto
                {
                    RoomNumber = room.RoomNumber,
                    Type = room.Type,
                    BasePrice = room.BasePrice,
                    Capacity = room.Capacity,
                    IsAvailable = room.IsAvailable,
                    Description = room.GetDescription()
                };

                return CreatedAtAction(nameof(GetRoom), new { roomNumber = room.RoomNumber }, roomDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}

