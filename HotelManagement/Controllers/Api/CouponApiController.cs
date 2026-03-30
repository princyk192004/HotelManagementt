using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Data;
using HotelManagement.Models.Entities;

namespace HotelManagement.Controllers.Api
{
    [ApiController]
    [Route("api/coupon")]
    public class CouponApiController : ControllerBase
    {
        private readonly LuxeHotelsDbContext _context;

        public CouponApiController(LuxeHotelsDbContext context)
        {
            _context = context;
        }

        // ➕ Add Coupon (POST /api/coupon)
        [HttpPost]
        public async Task<IActionResult> AddCoupon([FromBody] Coupon coupon)
        {
            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();
            return Ok(new { Message = "Coupon added successfully", Coupon = coupon });
        }

        // 📜 Get All Coupons (GET /api/coupon)
        [HttpGet]
        public async Task<IActionResult> GetCoupons()
        {
            var coupons = await _context.Coupons.OrderByDescending(c => c.Id).ToListAsync();
            return Ok(coupons);
        }

        // 🔍 Get Coupon by Code (GET /api/coupon/{code})
        [HttpGet("{code}")]
        public async Task<IActionResult> GetCouponByCode(string code)
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == code);

            if (coupon == null)
                return NotFound("Coupon not found");

            if (!coupon.IsActive)
                return BadRequest("Coupon is inactive");

            if (coupon.ExpiryDate < DateTime.Now)
                return BadRequest("Coupon expired");

            return Ok(coupon);
        }
    }
}
