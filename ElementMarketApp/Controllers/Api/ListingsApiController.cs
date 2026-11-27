/*
 Author: Maxime Aubin
Purpose: REST API for marketplace listings (browse, sell, cancel)
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    [ApiController]
    [Route("api/listings")]
    public class ListingsApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IListingService _listingService;
        private readonly UserManager<User> _userManager;

        public ListingsApiController(AppDbContext db, IListingService listingService, UserManager<User> userManager)
        {
            _db = db;
            _listingService = listingService;
            _userManager = userManager;
        }

        /// <summary>GET /api/listings — all active listings, cheapest first. Optional filter: ?elementId=1</summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ListingDto>>> GetAll([FromQuery] int? elementId)
        {
            IQueryable<Listing> query = _db.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .Where(l => l.IsActive);

            if (elementId.HasValue)
            {
                query = query.Where(l => l.ElementId == elementId.Value);
            }

            List<Listing> listings = await query
                .OrderBy(l => l.PricePerUnit)
                .ThenBy(l => l.ListingDate)
                .ToListAsync();

            return listings.Select(ListingDto.From).ToList();
        }

        /// <summary>GET /api/listings/5 — one listing with its element and seller.</summary>
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<ListingDto>> Get(int id)
        {
            Listing? listing = await _db.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .FirstOrDefaultAsync(l => l.Id == id);

            return listing == null ? NotFound() : ListingDto.From(listing);
        }

        /// <summary>GET /api/listings/mine — the signed-in seller's active listings, newest first.</summary>
        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<ListingDto>>> Mine()
        {
            List<Listing> listings = await _listingService.GetActiveListingsForSellerAsync(_userManager.GetUserId(User)!);
            return listings.Select(ListingDto.From).ToList();
        }

        /// <summary>POST /api/listings — create a listing for the signed-in user. Body: { "elementId": 1, "pricePerUnit": 10.50, "quantity": 5 }</summary>
        [HttpPost]
        public async Task<ActionResult<ListingDto>> Create(CreateListingRequest request)
        {
            var result = await _listingService.CreateListingAsync(_userManager.GetUserId(User)!, request.ElementId, request.PricePerUnit, request.Quantity);
            if (!result.Succeeded)
            {
                return BadRequest(new { error = result.Error });
            }

            Listing created = await _db.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .FirstAsync(l => l.Id == result.Value!.Id);

            return CreatedAtAction(nameof(Get), new { id = created.Id }, ListingDto.From(created));
        }

        /// <summary>DELETE /api/listings/5 — cancel one of the signed-in seller's own listings.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _listingService.CancelListingAsync(id, _userManager.GetUserId(User)!);
            return result.Succeeded ? NoContent() : NotFound(new { error = result.Error });
        }
    }
}
