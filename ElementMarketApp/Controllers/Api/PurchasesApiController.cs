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
    [ApiController]
    [Route("api/purchases")]
    public class PurchasesApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IPurchaseService _purchaseService;
        private readonly UserManager<User> _userManager;

        public PurchasesApiController(AppDbContext db, IPurchaseService purchaseService, UserManager<User> userManager)
        {
            _db = db;
            _purchaseService = purchaseService;
            _userManager = userManager;
        }

        /// <summary>GET /api/purchases — the signed-in buyer's purchases, newest first.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetMine()
        {
            List<Purchase> purchases = await _purchaseService.GetPurchasesForBuyerAsync(_userManager.GetUserId(User)!);
            return purchases.Select(PurchaseDto.From).ToList();
        }

        /// <summary>POST /api/purchases — buy units from one listing. Body: { "listingId": 1, "quantity": 2 }</summary>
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

        /// <summary>POST /api/purchases/many — buy from several listings at once, all-or-nothing. Body: [ { "listingId": 1, "quantity": 2 }, ... ]</summary>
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

        /// <summary>loads the element and seller so the response DTOs are complete.</summary>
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
