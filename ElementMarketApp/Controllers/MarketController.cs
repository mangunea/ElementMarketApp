using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class MarketController : Controller
    {
        public IActionResult Market()
        {
            return View();
        }
    }
}
