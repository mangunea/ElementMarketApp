/*
 Author: Alessandra Mangune
Purpose: 
 */
using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.Services.SearchServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    /// <summary>formula search (public but buying needs a login)</summary>
    public class FormulaController : Controller
    {
        /// <summary>the formula buisness logic</summary>
        private readonly IFormulaSearchService _formulaService;

        /// <summary>buy business logic</summary>
        private readonly IPurchaseService _purchaseService;

        /// <summary>creates the controller</summary>
        public FormulaController(IFormulaSearchService formulaService, IPurchaseService purchaseService)
        {
            _formulaService = formulaService;
            _purchaseService = purchaseService;
        }

        /// <summary>shows the formula search page (results load through the Web API)</summary>
        public IActionResult FormulaIndex() => View();

        /// <summary>re-runs the search on the server and buys every chosen listing in one go.</summary>
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(string formula)
        {
            var search = await _formulaService.SearchAsync(formula);
            if (!search.IsComplete)
            {
                TempData["Error"] = search.Error ?? "Not everything for that formula is available anymore.";
                return RedirectToAction(nameof(FormulaIndex));
            }

            var requests = search.Lines.SelectMany(l => l.Picks).Select(p => new PurchaseRequest(p.Listing.Id, p.Quantity)).ToList();
            var result = await _purchaseService.BuyManyAsync(User.GetUserId(), requests);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(FormulaIndex));
            }

            TempData["Message"] = $"Bought everything needed for {search.Formula}.";
            return RedirectToAction("PurchaseIndex", "Purchase");
        }
    }
}
