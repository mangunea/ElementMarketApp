/*
 Author: Alessandra
Purpose:
 */

using System.ComponentModel.DataAnnotations.Schema;
using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.ListingServices
{
    /// <summary>operations for sellers.</summary>
    public interface IListingService
    {
        /// <summary>creates a listing after validating quantity and price range.</summary>
        Task<OperationResult<Listing>> CreateListingAsync(string sellerId, int atomicNumber, decimal unitPrice, int quantity);
        /// <summary>gets a seller's active listings newest first</summary>
        Task<List<Listing>> GetActiveListingsForSellerAsync(string sellerId);
        /// <summary>seller removes their listing</summary>
        Task<OperationResult> CancelListingAsync(int listingId, string sellerId);

    }

    public class ListingService : ServiceBase, IListingService
    {
        /// <summary>largest quantity allowed in one listing.</summary>
        public const int MaxQuantity = 1000000;

        /// <summary>rule that validates prices.</summary>
        private readonly IPriceRange _priceRangePolicy;

        /// <summary>creates the service.</summary>
        public ListingService(AppDbContext context, IPriceRange priceRangePolicy) : base(context)
        {
            _priceRangePolicy = priceRangePolicy;
        }

        /// <summary>create a listing that checks rules first and then finds the element if exists</summary>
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

        /// <summary>get all the lsitings that the seller has</summary>
        public Task<List<Listing>> GetActiveListingsForSellerAsync(string sellerId)
        {
            return _context.Listings
                .Include(l => l.Element)
                .Where(l => l.SellerId == sellerId && l.IsActive)
                .OrderByDescending(l => l.ListingDate)
                .ToListAsync();
        }

        /// <summary>cancel the listing</summary>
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
    