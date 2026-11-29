/*
 Author: Maxime Aubin
Purpose: REST API for marketplace listings (browse, sell, cancel)
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using ElementMarketApp.Services.ListingPurchaseServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>REST API for marketplace listings: browse, sell and cancel</summary>
    /// <param name="db">database context used to read listings</param>
    /// <param name="listingService">business logic for creating, listing and cancelling listings</param>
    /// <param name="userManager">identity service used to find the signed in user</param>
    [ApiController]
    [Route("api/listings")]
    public class ListingsApiController(AppDbContext db, IListingService listingService, UserManager<User> userManager) : ControllerBase
    {
        /// <summary>database context used to read listings</summary>
        private readonly AppDbContext _db = db;
        /// <summary>business logic for creating, listing and cancelling listings</summary>
        private readonly IListingService _listingService = listingService;
        /// <summary>identity service used to find the signed in user</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>GET /api/listings: all active listings, cheapest first, optional filter ?elementId=1</summary>
        /// <param name="elementId">atomic number to filter by, or null to get every active listing</param>
        /// <returns>the active listings, cheapest first</returns>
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

            List<Listing> listings = await query.ToListAsync();
            return listings.OrderBy(l => l.PricePerUnit).ThenBy(l => l.ListingDate).Select(ListingDto.From).ToList();
        }

        /// <summary>GET /api/listings/5: one listing with its element and seller</summary>
        /// <param name="id">id of the listing</param>
        /// <returns>the listing, or NotFound if it does not exist</returns>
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

        /// <summary>GET /api/listings/mine: the signed in seller's active listings, newest first</summary>
        /// <returns>the signed in user's active listings</returns>
        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<ListingDto>>> Mine()
        {
            List<Listing> listings = await _listingService.GetActiveListingsForSellerAsync(_userManager.GetUserId(User)!);
            return listings.Select(ListingDto.From).ToList();
        }

        /// <summary>POST /api/listings: create a listing for the signed in user, body: { "elementId": 1, "pricePerUnit": 10.50, "quantity": 5 }</summary>
        /// <param name="request">the body of the request: the element, the price per unit and the quantity</param>
        /// <returns>the new listing, or BadRequest with the reason if it could not be created</returns>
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

        /// <summary>DELETE /api/listings/5: cancel one of the signed in seller's own listings</summary>
        /// <param name="id">id of the listing to cancel</param>
        /// <returns>NoContent when cancelled, or NotFound with the reason if it could not be cancelled</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _listingService.CancelListingAsync(id, _userManager.GetUserId(User)!);
            return result.Succeeded ? NoContent() : NotFound(new { error = result.Error });
        }
    }
}
