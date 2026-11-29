/*
 Author: Alessandra
Purpose: The main controller for the landing page
 */
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// the main controller for the landing page
    /// </summary>
    public class HomeController : Controller
    {

        /// <summary>
        /// shows the home page
        /// </summary>
        /// <returns>the index view</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// plain error message
        /// </summary>
        /// <returns>text asking the user to go back and try again</returns>
        public IActionResult Error()
        {
            return Content("Something went wrong. Please go back and try again.");
        }
    }
}
