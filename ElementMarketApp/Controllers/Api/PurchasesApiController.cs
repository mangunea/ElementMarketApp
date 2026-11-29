/*
 Author: Maxime Aubin
Purpose: REST API for buying from listings and viewing purchase history
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>REST API for buying from listings and viewing purchase history</summary>
    /// <param name="db">database context used to load the details of a purchase</param>
    /// <param name="purchaseService">business logic for buying listings and reading purchases</param>
    /// <param name="userManager">identity service used to find the signed in user</param>
    [ApiController]
    [Route("api/purchases")]
    public class PurchasesApiController(AppDbContext db, IPurchaseService purchaseService, UserManager<User> userManager) : ControllerBase
    {
        /// <summary>database context used to load the details of a purchase</summary>
        private readonly AppDbContext _db = db;
        /// <summary>business logic for buying listings and reading purchases</summary>
        private readonly IPurchaseService _purchaseService = purchaseService;
        /// <summary>identity service used to find the signed in user</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>GET /api/purchases: the signed in buyer's purchases, newest first</summary>
        /// <returns>the purchases made by the signed in user</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetMine()
        {
            List<Purchase> purchases = await _purchaseService.GetPurchasesForBuyerAsync(_userManager.GetUserId(User)!);
            return purchases.Select(PurchaseDto.From).ToList();
        }

        /// <summary>POST /api/purchases: buy units from one listing, body: { "listingId": 1, "quantity": 2 }</summary>
        /// <param name="request">the body of the request: the listing and the number of units to buy</param>
        /// <returns>the new purchase, or BadRequest with the reason if it could not be made</returns>
        [HttpPost]
        public async Task<ActionResult<PurchaseDto>> Buy(PurchaseRequest request)
        {
            var result = await _purchaseService.BuyAsync(_userManager.GetUserId(User)!, request.ListingId, request.Quantity);
            if (!result.Succeeded)
            {
                return BadRequest(new { error = result.Error });
            }

            await LoadDetailsAsync([result.Value!]);
            return CreatedAtAction(nameof(GetMine), PurchaseDto.From(result.Value!));
        }

        /// <summary>POST /api/purchases/many: buy from several listings at once, all or nothing, body: [ { "listingId": 1, "quantity": 2 }, ... ]</summary>
        /// <param name="requests">the body of the request: the listings and the number of units to buy from each</param>
        /// <returns>the new purchases, or BadRequest with the reason if nothing could be bought</returns>
        [HttpPost("many")]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> BuyMany(IReadOnlyCollection<PurchaseRequest> requests)
        {
            var result = await _purchaseService.BuyManyAsync(_userManager.GetUserId(User)!, requests);
            if (!result.Succeeded)
            {
                return BadRequest(new { error = result.Error });
            }

            await LoadDetailsAsync(result.Value!);
            return CreatedAtAction(nameof(GetMine), result.Value!.Select(PurchaseDto.From).ToList());
        }

        /// <summary>loads the element and seller so the response DTOs are complete</summary>
        /// <param name="purchases">the purchases whose element and seller should be loaded</param>
        private async Task LoadDetailsAsync(IEnumerable<Purchase> purchases)
        {
            foreach (Purchase p in purchases)
            {
                await _db.Entry(p).Reference(p => p.Element).LoadAsync();
                await _db.Entry(p).Reference(p => p.Seller).LoadAsync();
            }
        }
    }
}
