using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Controllers
{
    public class HotelController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Search()
        {
            return View();
        }

        public IActionResult Rooms(int hotelId)
        {
            // Placeholder for Rooms page
            ViewBag.HotelId = hotelId;
            return Content($"Rooms page for Hotel ID: {hotelId} is under construction.");
        }
    }
}
