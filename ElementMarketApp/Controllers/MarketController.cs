/*
 Author: Alessandra Mangune
Purpose: 
 */

using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class MarketController : Controller
    {
        public IActionResult MarketIndex()
        {
            return View();
        }
    }
}
