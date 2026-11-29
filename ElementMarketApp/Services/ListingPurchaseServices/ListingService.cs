/*
 Author: Alessandra
Purpose: the business logic for sellers: creating listings, listing what a seller is selling, and cancelling a listing
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.ListingPurchaseServices
{
    /// <summary>operations for sellers.</summary>
    public interface IListingService
    {
        /// <summary>creates a listing after validating quantity and price range</summary>
        /// <param name="sellerId">id of the user who is selling</param>
        /// <param name="atomicNumber">atomic number of the element being sold</param>
        /// <param name="unitPrice">price the seller asks for one unit</param>
        /// <param name="quantity">number of units the seller has</param>
        /// <returns>the new listing, or a failure with the reason if the quantity, element or price is not valid</returns>
        Task<OperationResult<Listing>> CreateListingAsync(string sellerId, int atomicNumber, decimal unitPrice, int quantity);

        /// <summary>gets a seller's active listings newest first</summary>
        /// <param name="sellerId">id of the seller</param>
        /// <returns>the seller's active listings, with their elements loaded</returns>
        Task<List<Listing>> GetActiveListingsForSellerAsync(string sellerId);

        /// <summary>seller removes their listing</summary>
        /// <param name="listingId">id of the listing to cancel</param>
        /// <param name="sellerId">id of the user asking, it must be the seller of the listing</param>
        /// <returns>a success, or a failure if the listing does not exist, is not theirs, or is already inactive</returns>
        Task<OperationResult> CancelListingAsync(int listingId, string sellerId);

    }

    /// <summary>the business logic for sellers, it validates and saves listings</summary>
    /// <param name="context">database context used to read elements and save listings</param>
    /// <param name="priceRangePolicy">rule that decides which prices are allowed for an element</param>
    public class ListingService(AppDbContext context, IPriceRange priceRangePolicy) : ServiceBase(context), IListingService
    {
        /// <summary>largest quantity allowed in one listing.</summary>
        public const int MaxQuantity = 1000000;

        /// <summary>rule that validates prices.</summary>
        private readonly IPriceRange _priceRangePolicy = priceRangePolicy;

        /// <summary>create a listing that checks rules first and then finds the element if exists</summary>
        /// <param name="sellerId">id of the user who is selling</param>
        /// <param name="atomicNumber">atomic number of the element being sold</param>
        /// <param name="unitPrice">price the seller asks for one unit, it is rounded to two decimals</param>
        /// <param name="quantity">number of units the seller has, between 1 and the maximum</param>
        /// <returns>the new listing, or a failure with the reason if the quantity, element or price is not valid</returns>
        public async Task<OperationResult<Listing>> CreateListingAsync(string sellerId, int atomicNumber, decimal unitPrice, int quantity)
        {

            if (quantity < 1 || quantity > MaxQuantity)
            {
                return OperationResult<Listing>.Failure($"Quantity must be between 1 and {MaxQuantity}.");
            }

            Element? element = await _context.Elements.FindAsync(atomicNumber);
            if (element == null)
            {
                return OperationResult<Listing>.Failure("That element does not exist.");
            }

            decimal price = Math.Round(unitPrice, 2);
            if (!_priceRangePolicy.IsWithinRange(element, price))
            {
                PriceRange range = _priceRangePolicy.GetRange(element);
                return OperationResult<Listing>.Failure($"Price for {element.ElementName} must be between {range.Min:0.00} and {range.Max:0.00}.");
            }

            var listing = new Listing { ElementId = atomicNumber, SellerId = sellerId, PricePerUnit = price, AvailableQuantity = quantity, ListingDate = DateTime.UtcNow };
            _context.Listings.Add(listing);
            await _context.SaveChangesAsync();
            return OperationResult<Listing>.Success(listing);
        }

        /// <summary>get all the listings that the seller has that are still for sale, newest first</summary>
        /// <param name="sellerId">id of the seller</param>
        /// <returns>the seller's active listings, with their elements loaded</returns>
        public Task<List<Listing>> GetActiveListingsForSellerAsync(string sellerId)
        {
            return _context.Listings
                .Include(l => l.Element)
                .Where(l => l.SellerId == sellerId && l.IsActive)
                .OrderByDescending(l => l.ListingDate)
                .ToListAsync();
        }

        /// <summary>cancel the listing, it is hidden and kept in the database</summary>
        /// <param name="listingId">id of the listing to cancel</param>
        /// <param name="sellerId">id of the user asking, it must be the seller of the listing</param>
        /// <returns>a success, or a failure if the listing does not exist, is not theirs, or is already inactive</returns>
        public async Task<OperationResult> CancelListingAsync(int listingId, string sellerId)
        {
            Listing? listing = await _context.Listings.FindAsync(listingId);
            if (listing == null || listing.SellerId != sellerId || !listing.IsActive)
            {
                return OperationResult.Failure("Listing not found.");
            }

            listing.IsActive = false;
            await _context.SaveChangesAsync();
            return OperationResult.Success();
        }
    }

}
    