using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
