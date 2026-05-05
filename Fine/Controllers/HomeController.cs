using Microsoft.AspNetCore.Mvc;

namespace Fine.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
