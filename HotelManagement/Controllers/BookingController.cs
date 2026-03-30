using Microsoft.AspNetCore.Mvc;
using HotelManagement.Models;
using HotelManagement.Services;
using Microsoft.AspNetCore.Authentication;

namespace HotelManagement.Controllers
{
    public class BookingController : Controller
    {
        private readonly IEmailService _emailService;

        public BookingController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult GoogleLogin(string returnUrl = "/")
        {
            var properties = new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleResponse", new { returnUrl })
            };
            return Challenge(properties, Microsoft.AspNetCore.Authentication.Google.GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse(string returnUrl = "/")
        {
            var result = await HttpContext.AuthenticateAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            if (!result.Succeeded) return RedirectToAction("Login");

            var name = result.Principal.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
            var email = result.Principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            // Pass this info to a tiny view that saves it to localStorage and redirects
            ViewBag.UserName = (string?)name;
            ViewBag.UserEmail = (string?)email;
            ViewBag.ReturnUrl = (string?)returnUrl;

            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Rooms(int hotelId)
        {
            ViewBag.HotelId = hotelId;
            return View();
        }

        public IActionResult Booking(int roomId)
        {
            ViewBag.RoomId = roomId;
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Confirmation()
        {
            return View();
        }

        public IActionResult History()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmBooking([FromBody] BookingRequest request)
        {
            if (string.IsNullOrEmpty(request.UserName) || string.IsNullOrEmpty(request.Email))
            {
                return BadRequest("UserName and Email are required.");
            }

            // In a hackathon, we'll generate a random reservation ID
            string reservationId = $"#LXH-{new Random().Next(100000, 999999)}";

            try
            {
                // Trigger SMTP email confirmation
                await _emailService.SendBookingConfirmation(request, reservationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfirmBooking Error: {ex.Message}");
            }

            return Ok(new { ReservationId = reservationId, Success = true });
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Hotel");
        }
    }
}
