using Microsoft.AspNetCore.Mvc;
using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Controllers
{
    ///<summary>handles the accounts</summary>
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
