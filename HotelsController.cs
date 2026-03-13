using Microsoft.AspNetCore.Mvc;
using LuxuryHotels.Models;
using LuxuryHotels.Services;

namespace LuxuryHotels.Controllers
{
    public class HotelsController : Controller
    {
        private readonly HotelService _hotelService;

        public HotelsController()
        {
            _hotelService = new HotelService();
        }

        public IActionResult Index()
        {
            var hotels = _hotelService.GetHotels();
            return View(hotels);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult HotelGrece()
        {
            
            return View();
        }

        public IActionResult PicchuHotel()
        {

            return View();
        }
        public IActionResult DubaiHotel()
        {

            return View();
        }
        public IActionResult BaliHotel()
        {

            return View();
        }
        public IActionResult KyotoHotel()
        {

            return View();
        }
        public IActionResult MaldivesHotel()
        {

            return View();
        }

        public IActionResult ReefHotel()
        {

            return View();
        }
        public IActionResult VeniceHotel()
        {

            return View();
        }
    }
}
