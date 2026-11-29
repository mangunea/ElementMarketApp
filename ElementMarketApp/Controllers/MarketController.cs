/*
Author: Alessandra Mangune
Purpose: buy side of the marketplace: search an element by atomic number, show one listing, and buy from a listing
 */

using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.Services.SearchServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// searching an element by atomic number, showing one listing, and buying from it
    /// </summary>
    public class MarketController: Controller
    {
        /// <summary>logic that finds the elements, listings and their chat messages</summary>
        private readonly IElementSearchService _searchService;

        /// <summary>logic that buys listings</summary>
        private readonly IPurchaseService _purchaseService;
        /// <summary>
        /// creates the controller
        /// </summary>
        /// <param name="searchService">logic that finds elements, listings and their chat messages</param>
        /// <param name="purchaseService">logic that buys listings</param>
        public MarketController(IElementSearchService searchService, IPurchaseService purchaseService)
        {
            _searchService = searchService;
            _purchaseService = purchaseService;
        }

        /// <summary>
        /// shows the buy page. If an atomic number is given, it also shows that element and the listings selling it
        /// </summary>
        /// <param name="atomicNum">atomic number to search for, or null to show only the search box</param>
        /// <returns>MarketIndex view with the search results</returns>
        public async Task<IActionResult> MarketIndex(int? atomicNum)
        {
            var model = new MarketSearchViewModel { AtomicNum = atomicNum };
            if (atomicNum.HasValue)
            {
                model.Element = await _searchService.FindByAtomicNumberAsync(atomicNum.Value);
                if (model.Element != null)
                {
                    model.Listings = await _searchService.GetListingsForElementAsync(atomicNum.Value);
                }
            }
            return View(model);
        }

        /// <summary>
        /// shows one listing with the buy form and the chat panel
        /// </summary>
        /// <param name="id">id of the listing to show</param>
        /// <returns>MarketDetails view, or NotFound if the listing does not exist</returns>
        public async Task<IActionResult> MarketDetails(int id)
        {
            var listing = await _searchService.GetListingAsync(id);
            if (listing == null)
            {
                return NotFound();
            }

            var model = new ListingDetailsViewModel { Listing = listing, IsAuthenticated = User.Identity?.IsAuthenticated == true };
            if (model.IsAuthenticated)
            {
                string userId = User.GetUserId();
                model.IsOwner = listing.SellerId == userId;
                model.CurrentUserId = userId;
            }
            model.Messages = await _searchService.GetMessagesForListingAsync(id);
            return View(model);
        }

        /// <summary>
        /// uys units from a listing. A seller can buy their own listing.
        /// </summary>
        /// <param name="listingId">id of the listing to buy from</param>
        /// <param name="quantity">number of units to buy</param>
        /// <returns>
        /// My purchases on success, otherwise a redirect back to the listing with an error message.
        /// </returns>
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(int listingId, int quantity)
        {
            var result = await _purchaseService.BuyAsync(User.GetUserId(), listingId, quantity);
            if (!result.Succeeded)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(MarketDetails), new { id = listingId });
            }

            TempData["Message"] = "Purchase complete!";
            return RedirectToAction("PurchaseIndex", "Purchase");
        }
    }
}
