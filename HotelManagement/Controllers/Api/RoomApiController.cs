using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Data;
using HotelManagement.Models.Entities;

namespace HotelManagement.Controllers.Api
{
    [ApiController]
    [Route("api/room")]
    public class RoomApiController : ControllerBase
    {
        private readonly LuxeHotelsDbContext _context;

        public RoomApiController(LuxeHotelsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _context.Rooms.ToListAsync();
            return Ok(rooms);
        }

        [HttpGet("{hotelId}")]
        public async Task<IActionResult> GetRoomsByHotel(int hotelId)
        {
            var rooms = await _context.Rooms.Where(r => r.HotelId == hotelId).ToListAsync();

            if (!rooms.Any())
            {
                return NotFound($"No rooms found for Hotel ID {hotelId}");
            }

            return Ok(rooms);
        }
    }
}
