using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
