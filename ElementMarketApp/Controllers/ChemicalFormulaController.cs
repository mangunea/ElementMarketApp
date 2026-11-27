/*
 Author: Maxime Aubin
Purpose: 
 */
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    public class ChemicalFormulaController : Controller
    {
        public IActionResult ChemicalFormulaIndex()
        {
            return View();
        }
    }
}
