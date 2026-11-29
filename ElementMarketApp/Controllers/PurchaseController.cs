/*
 Author: Alessandra Mangune
Purpose: shows the purchases of the logged in buyer
 */

using Microsoft.AspNetCore.Mvc;

using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Controllers
{
    /// <summary>shows the buyer the purchases they have made</summary>
    /// <param name="purchaseService">business logic that reads purchases</param>
    /// <param name="userManager">identity service used to find the signed in user</param>
    public class PurchaseController(IPurchaseService purchaseService, UserManager<User> userManager) : Controller
    {
        /// <summary>business logic that reads purchases</summary>
        private readonly IPurchaseService _purchaseService = purchaseService;
        /// <summary>identity service used to find the signed in user</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>shows the logged in buyer every purchase they have made</summary>
        /// <returns>the PurchaseIndex view with the buyer's purchases</returns>
        public async Task<IActionResult> PurchaseIndex()
        {
            string buyerId = _userManager.GetUserId(User)!;
            List<Purchase> purchases = await _purchaseService.GetPurchasesForBuyerAsync(buyerId);
            return View(new PurchaseIndexViewModel { Purchases = purchases });
        }
    }
}
