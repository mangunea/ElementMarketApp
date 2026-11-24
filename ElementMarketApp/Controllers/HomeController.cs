/*
 Author: Alessandra
Purpose: The main controller for the landing page
 */
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    ///<summary>the home page</summary>
    public class HomeController : Controller
    {
        ///<summary>shows the landing page</summary>
        public IActionResult Index()
        {
            return View();
        }
        
        ///<summary>shows a simple error message</summary>
        public IActionResult Error()
        {
            return Content("Something went wrong. Please go back and try again.");
        }
    }
}
