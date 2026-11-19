using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
