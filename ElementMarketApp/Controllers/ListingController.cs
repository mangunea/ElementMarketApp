/*
 Author: Alessandra Mangune
Purpose: creates a listing and the currently selling and cancels a listing
 */

using ElementMarketApp.Models;
using ElementMarketApp.ViewModels;
using ElementMarketApp.Services.ListingServices;
using ElementMarketApp.Services.SearchServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElementMarketApp.Controllers
{
    /// <summary>Seller-facing pages. Requires login.</summary>
    [Authorize]
    public class ListingsController : Controller
    {
        /// <summary>Sell business logic.</summary>
        private readonly IListingService _listingService;

        /// <summary>Element lookup.</summary>
        private readonly IElementSearchService _searchService;

        /// <summary>Creates the controller.</summary>
        public ListingsController(IListingService listingService, IElementSearchService searchService)
        {
            _listingService = listingService;
            _searchService = searchService;
        }

        /// <summary>Shows the sell form.</summary>
        [HttpGet]
        public async Task<IActionResult> CreateListing(int? atomicNumber)
        {
            var model = new CreateListingViewModel { AtomicNum = atomicNumber ?? 1, Elements = await BuildElementListAsync() };
            return View(model);
        }

        /// <summary>Creates the listing.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateListingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _listingService.CreateListingAsync(User.GetUserId(), model.AtomicNum, model.PricePerUnit, model.AvailableQuantity);
                if (result.Succeeded)
                {
                    TempData["Message"] = "Your element is now for sale.";
                    return RedirectToAction(nameof(MySelling));
                }
                ModelState.AddModelError(string.Empty, result.Error!);
            }

            model.Elements = await BuildElementListAsync();
            return View(model);
        }

        /// <summary>Shows what the user is currently selling.</summary>
        public async Task<IActionResult> MySelling() => View(await _listingService.GetActiveListingsForSellerAsync(User.GetUserId()));

        /// <summary>Cancels one of the user's listings.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _listingService.CancelListingAsync(id, User.GetUserId());
            TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded ? "Listing removed." : result.Error;
            return RedirectToAction(nameof(MySelling));
        }

        /// <summary>Builds the element dropdown.</summary>
        private async Task<List<SelectListItem>> BuildElementListAsync()
        {
            var elements = await _searchService.GetAllAsync();
            return elements.Select(e => new SelectListItem(
                $"{e.AtomicNum} - {e.Symbol} - {e.ElementName}",
                e.AtomicNum.ToString())).ToList();
        }
    }
}
