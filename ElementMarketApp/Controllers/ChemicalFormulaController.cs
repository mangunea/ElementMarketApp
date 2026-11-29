/*
 Author: Alessandra Mangune
Purpose: formula search page and then buy everything
 */

using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.Services.SearchServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// shows the chemical formula search page and vuys everything the formula needs
    /// </summary>
    public class ChemicalFormulaController: Controller
    {
        /// <summary>the formula buisness logic</summary>
        private readonly IFormulaSearchService _formulaService;

        /// <summary>buy business logic</summary>
        private readonly IPurchaseService _purchaseService;
        
        /// <summary>
        /// creates the controller
        /// </summary>
        /// <param name="formulaService">buisness logic that parses the formula and finds the lsitings</param>
        /// <param name="purchaseService">buisness logic that buys the listing</param>
        public ChemicalFormulaController(IFormulaSearchService formulaService, IPurchaseService purchaseService)
        {
            _formulaService = formulaService;
            _purchaseService = purchaseService;
        }

        /// <summary>
        /// shows the formula search page, results load thru web api
        /// </summary>
        /// <returns>the chemicalformulaindex view</returns>
        public IActionResult ChemicalFormulaIndex() => View();

        /// <summary>
        /// buys every listing in one go, all or nothing
        /// </summary>
        /// <param name="formula">the chemical formuila to buy</param>
        /// <returns>redirect to my purchases on sucess</returns>
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(string formula)
        {
            var search = await _formulaService.SearchAsync(formula);
            if (!search.IsComplete)
            {
                TempData["Error"] = search.Error ?? "Not everything for that formula is available anymore.";
                return RedirectToAction(nameof(ChemicalFormulaIndex));
            }

            var requests = search.Lines.SelectMany(l => l.Picks).Select(p => new PurchaseRequest(p.Listing.Id, p.Quantity)).ToList();
            var result = await _purchaseService.BuyManyAsync(User.GetUserId(), requests);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(ChemicalFormulaIndex));
            }

            TempData["Message"] = $"Bought everything needed for {search.Formula}.";
            return RedirectToAction("PurchaseIndex", "Purchase");
        }
    }
}
