using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Data;
using HotelManagement.Models.Entities;

namespace HotelManagement.Controllers.Api
{
    [ApiController]
    [Route("api/booking")]
    public class BookingApiController : ControllerBase
    {
        private readonly LuxeHotelsDbContext _context;

        public BookingApiController(LuxeHotelsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto dto)
        {
            // 1. Validate User & Room
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return BadRequest("User not found correctly.");

            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == dto.RoomId);
            if (room == null) return BadRequest("Room not found.");

            // 2. Calculate Nights & Base Amount
            var nights = (dto.CheckOut - dto.CheckIn).Days;
            if (nights <= 0) nights = 1;
            decimal baseTotal = room.Price * nights;

            // 3. Discount Logic
            decimal discountValue = 0;
            string? appliedCoupon = null;

            // Priority: Check coupon first
            if (!string.IsNullOrEmpty(dto.CouponCode))
            {
                var coupon = await _context.Coupons.FirstOrDefaultAsync(c => 
                    c.Code == dto.CouponCode && c.IsActive && c.ExpiryDate > DateTime.Now);
                
                if (coupon != null)
                {
                    if (coupon.DiscountPercent.HasValue)
                        discountValue = baseTotal * coupon.DiscountPercent.Value / 100;
                    else if (coupon.FlatAmount.HasValue)
                        discountValue = coupon.FlatAmount.Value;
                    
                    appliedCoupon = coupon.Code;
                }
            }

            // Fallback: Check for First Time User discount if no coupon applied
            if (appliedCoupon == null && user.IsFirstTime)
            {
                discountValue = baseTotal * 15 / 100; 
                appliedCoupon = "WELCOME15 (Auto)";
            }

            decimal finalTotal = baseTotal - discountValue;

            // 4. Create record
            var booking = new Booking
            {
                UserId = user.Id,
                RoomId = dto.RoomId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                TotalAmount = finalTotal,
                CouponCode = appliedCoupon,
                Status = "Confirmed",
                ReservationId = "PENDING"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // 5. Generate Professional ID: LXH-0001
            booking.ReservationId = $"LXH-{booking.Id.ToString("D4")}";
            
            // Mark user as no longer first-time
            user.IsFirstTime = false;
            await _context.SaveChangesAsync();

            return Ok(new { ReservationId = booking.ReservationId, TotalAmount = booking.TotalAmount, Success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetBookings([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email)) return BadRequest("Email required.");

            var bookings = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.Hotel)
                .Where(b => b.User!.Email == email)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new {
                    b.Id,
                    b.ReservationId,
                    b.CheckIn,
                    b.CheckOut,
                    b.TotalAmount,
                    b.Status,
                    HotelName = b.Room!.Hotel!.Name,
                    RoomType = b.Room.Type
                })
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound("Booking not found.");

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Ok(new { Success = true, Message = "Booking cancelled successfully." });
        }
    }

    public class BookingCreateDto
    {
        public string Email { get; set; } = string.Empty;
        public int RoomId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string? CouponCode { get; set; }
    }
}
