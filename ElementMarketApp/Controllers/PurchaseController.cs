/*
 Author: Alessandra Mangune
Purpose: 
 */

using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class PurchaseController : Controller
    {
        public IActionResult PurchaseIndex()
        {
            return View();
        }
    }
}
