using Microsoft.AspNetCore.Mvc;

namespace act2mid.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
