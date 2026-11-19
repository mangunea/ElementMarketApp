using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class ChemicalFormulaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
