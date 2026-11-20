/*
 Author: Alessandra
Purpose: The main controller for the landing page
 */
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return Content("Something went wrong. Please go back and try again.");
        }
    }
}
