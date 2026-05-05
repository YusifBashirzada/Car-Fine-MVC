using Microsoft.AspNetCore.Mvc;

namespace Fine.Controllers
{
    public class FineController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
