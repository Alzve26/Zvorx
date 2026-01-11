using Microsoft.AspNetCore.Mvc;

namespace Zvorx.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
