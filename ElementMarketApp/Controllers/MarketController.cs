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
    public class MarketController: Controller
    {
        private readonly IElementSearchService _searchService;
        /// <summary>buy business logic</summary>
        private readonly IPurchaseService _purchaseService;
        /// <summary>creates the controller</summary>
        public MarketController(IElementSearchService searchService, IPurchaseService purchaseService)
        {
            _searchService = searchService;
            _purchaseService = purchaseService;
        }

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

        /// <summary>shows one listing with the buy form and the chat panel</summary>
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

        /// <summary>buys units from a listing (a seller may buy their own)</summary>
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
