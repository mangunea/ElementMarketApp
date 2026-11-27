/*
 Author: Maxime Aubin
Purpose: 
 */
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult ChatIndex()
        {
            return View();
        }
    }
}
