
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Data;
using HotelManagement.Models.Entities;

namespace HotelManagement.Controllers.Api
{
    [ApiController]
    [Route("api/hotel")]
    public class HotelApiController : ControllerBase
    {
        private readonly LuxeHotelsDbContext _context;

        public HotelApiController(LuxeHotelsDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHotels([FromQuery] string? location)
        {
            var query = _context.Hotels.AsQueryable();

            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(h => h.Location.Contains(location));
            }

            var hotels = await query.ToListAsync();

            if (!hotels.Any())
            {
                return NotFound($"No hotels found{(string.IsNullOrEmpty(location) ? "" : $" in {location}")}");
            }

            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHotelById(int id)
        {
            var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.Id == id);
            if (hotel == null) return NotFound($"Hotel with ID {id} not found");
            return Ok(hotel);
        }
    }
}
