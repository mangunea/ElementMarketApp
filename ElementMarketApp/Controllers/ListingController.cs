/*
 Author: Alessandra Mangune
Purpose: creates a listing and the currently selling and cancels a listing
 */

using ElementMarketApp.ViewModels;
using ElementMarketApp.Services.SearchServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ElementMarketApp.Services.ListingPurchaseServices;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// the sell form, list of what they are sellings, and cencelling a listing (needs to login)
    /// </summary>
    [Authorize]
    public class ListingController : Controller
    {
        /// <summary>sell business logic</summary>
        private readonly IListingService _listingService;

        /// <summary>element lookup dropdown</summary>
        private readonly IElementSearchService _searchService;

        /// <summary>
        /// creates the controller
        /// </summary>
        /// <param name="listingService">logic for creating, listing and cancelling</param>
        /// <param name="searchService">logic to look for the elements for the dropdown</param>
        public ListingController(IListingService listingService, IElementSearchService searchService)
        {
            _listingService = listingService;
            _searchService = searchService;
        }


        /// <summary>
        /// shows the sell form with the element dropdown
        /// </summary>
        /// <param name="atomicNum">atomic number</param>
        /// <returns>the createlisting view</returns>
        [HttpGet]
        public async Task<IActionResult> CreateListing(int? atomicNum)
        {
            var model = new CreateListing { AtomicNum = atomicNum ?? 1, Elements = await BuildElementListAsync() };
            return View(model);
        }

        /// <summary>
        /// creates the listing from the submmited form.
        /// </summary>
        /// <param name="model">the sell form data</param>
        /// <returns>redirect to the currently selling page on sucess</returns>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateListing model)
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
            return View("CreateListing", model);
        }

        /// <summary>
        /// shows what the user is currently selling. Sold-out listings are not shown
        /// </summary>
        /// <returns>MySelling view with the user's active listings</returns>
        public async Task<IActionResult> MySelling(){
            var listings = await _listingService.GetActiveListingsForSellerAsync(User.GetUserId());
            return View(new MySellingViewModel { Listings = listings });
        }

        /// <summary>
        /// cancels one of the user's listings
        /// </summary>
        /// <param name="id">Id of the listing to cancel</param>
        /// <returns>redirect to the currently selling page with a success or error message</returns>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _listingService.CancelListingAsync(id, User.GetUserId());
            TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded ? "Listing removed." : result.Error;
            return RedirectToAction(nameof(MySelling));
        }

        /// <summary>
        /// builds the element dropdown
        /// </summary>
        /// <returns>the list of dropdown items</returns>
        private async Task<List<SelectListItem>> BuildElementListAsync()
        {
            var elements = await _searchService.GetAllAsync();
            return elements.Select(e => new SelectListItem($"{e.AtomicNum} - {e.Symbol} - {e.ElementName}", e.AtomicNum.ToString())).ToList();
        }
    }
}
