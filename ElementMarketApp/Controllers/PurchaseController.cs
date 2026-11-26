/*
 Author: Alessandra Mangune
Purpose: 
 */

using Microsoft.AspNetCore.Mvc;

using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using ElementMarketApp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ElementMarketApp.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly UserManager<User> _userManager;

        public PurchaseController(IPurchaseService purchaseService, UserManager<User> userManager)
        {
            _purchaseService = purchaseService;
            _userManager = userManager;
        }

        /// <summary>shows the logged in buyer every purchase they have made</summary>
        public async Task<IActionResult> PurchaseIndex()
        {
            string buyerId = _userManager.GetUserId(User)!;
            List<Purchase> purchases = await _purchaseService.GetPurchasesForBuyerAsync(buyerId);
            return View(new PurchaseIndexViewModel { Purchases = purchases });
        }
    }
}
