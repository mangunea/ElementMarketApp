/*
 Author: Alessandra Mangune
Purpose: 
 */

using Microsoft.AspNetCore.Mvc;

using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Controllers
{
    /// <summary>what the seller sees, though it needs login</summary>
    [Authorize]
    public class ListingController : Controller
    {
        private readonly IListingService _listingService;
        private readonly UserManager<User> _userManager;

        public ListingController(IListingService listingService, UserManager<User> userManager)
        {
            _listingService = listingService;
            _userManager = userManager;
        }

        /// <summary>shows the logged in seller everything they are currently selling</summary>
        public async Task<IActionResult> MySelling()
        {
            string sellerId = _userManager.GetUserId(User)!;
            List<Listing> listings = await _listingService.GetActiveListingsForSellerAsync(sellerId);
            return View(new MySellingViewModel { Listings = listings });
        }
    }
}
