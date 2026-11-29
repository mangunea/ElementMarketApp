/*
 Author: Alessandra Mangune
Purpose: the business logic for buyers: buying from one or several listings, and reading a buyer's purchases
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.ListingPurchaseServices
{
    /// <summary>the request to buy from a listing</summary>
    /// <param name="ListingId">id of the listing to buy from</param>
    /// <param name="Quantity">number of units to buy</param>
    public record PurchaseRequest(int ListingId, int Quantity);

    /// <summary>oerations for buyers.</summary>
    public interface IPurchaseService
    {
        /// <summary>buys from a listing</summary>
        /// <param name="buyerId">id of the user who is buying</param>
        /// <param name="listingId">id of the listing to buy from</param>
        /// <param name="quantity">number of units to buy</param>
        /// <returns>the purchase, or a failure with the reason if it could not be made</returns>
        Task<OperationResult<Purchase>> BuyAsync(string buyerId, int listingId, int quantity);

        /// <summary>buys from multiple listings (this is for the chemical formula) either everything succeeds or nothing</summary>
        /// <param name="buyerId">id of the user who is buying</param>
        /// <param name="requests">the listings to buy from and the number of units from each</param>
        /// <returns>the purchases made, or a failure with the reason if nothing could be bought</returns>
        Task<OperationResult<List<Purchase>>> BuyManyAsync(string buyerId, IReadOnlyCollection<PurchaseRequest> requests);

        /// <summary>gets a buyer's purchases, newest first</summary>
        /// <param name="buyerId">id of the buyer</param>
        /// <returns>the buyer's purchases, with their elements and sellers loaded</returns>
        Task<List<Purchase>> GetPurchasesForBuyerAsync(string buyerId);
    }

    /// <summary>the business logic for buyers, it checks the stock and records the purchases</summary>
    /// <param name="context">database context used to read listings and save purchases</param>
    public class PurchaseService(AppDbContext context) : ServiceBase(context), IPurchaseService
    {

        /// <summary>buys from one listing by using the buy many method with a single request</summary>
        /// <param name="buyerId">id of the user who is buying</param>
        /// <param name="listingId">id of the listing to buy from</param>
        /// <param name="quantity">number of units to buy</param>
        /// <returns>the purchase, or a failure with the reason if it could not be made</returns>
        public async Task<OperationResult<Purchase>> BuyAsync(string buyerId, int listingId, int quantity)
        {
            var result = await BuyManyAsync(buyerId, [new PurchaseRequest(listingId, quantity)]);
            return result.Succeeded
                ? OperationResult<Purchase>.Success(result.Value![0])
                : OperationResult<Purchase>.Failure(result.Error!);
        }

        /// <summary>
        /// buys from multiple listings, all the listings are checked first and everything is saved together,
        /// so either every purchase is made or none is
        /// </summary>
        /// <param name="buyerId">id of the user who is buying</param>
        /// <param name="requests">the listings to buy from and the number of units from each, requests for the same listing are added together</param>
        /// <returns>the purchases made, or a failure with the reason if nothing could be bought</returns>
        public async Task<OperationResult<List<Purchase>>> BuyManyAsync(string buyerId, IReadOnlyCollection<PurchaseRequest> requests)
        {
            if (requests.Count == 0 || requests.Any(r => r.Quantity <= 0))
            {
                return OperationResult<List<Purchase>>.Failure("Choose at least one unit to buy.");
            }

            Dictionary<int, int> wanted = requests.GroupBy(r => r.ListingId).ToDictionary(g => g.Key, g => g.Sum(r => r.Quantity));
            List<int> ids = [.. wanted.Keys];
            List<Listing> listings = await _context.Listings.Where(l => ids.Contains(l.Id)).ToListAsync();

            if (listings.Count != ids.Count)
            {
                return OperationResult<List<Purchase>>.Failure("A listing no longer exists.");
            }

            // validate everything first 
            foreach (Listing listing in listings)
            {
                if (!listing.IsActive || wanted[listing.Id] > listing.AvailableQuantity)
                {
                    return OperationResult<List<Purchase>>.Failure($"Listing #{listing.Id} no longer has {wanted[listing.Id]} unit(s) available.");
                }
            }

            var purchases = new List<Purchase>();
            foreach (Listing listing in listings)
            {
                int quantity = wanted[listing.Id];
                purchases.Add(new Purchase
                {
                    BuyerId = buyerId,
                    SellerId = listing.SellerId,
                    ElementId = listing.ElementId,
                    Quantity = quantity,
                    PricePerUnit = listing.PricePerUnit
                });
                listing.Remove(quantity);
            }

            _context.Purchases.AddRange(purchases);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return OperationResult<List<Purchase>>.Failure("Someone else just bought from that listing. Please try again.");
            }

            return OperationResult<List<Purchase>>.Success(purchases);
        }

        /// <summary>get all the purchases of the user, ordered by its purchase date, newest first</summary>
        /// <param name="buyerId">id of the buyer</param>
        /// <returns>the buyer's purchases, with their elements and sellers loaded</returns>
        public Task<List<Purchase>> GetPurchasesForBuyerAsync(string buyerId)
        {
            return _context.Purchases
                .Include(p => p.Element)
                .Include(p => p.Seller)
                .Where(p => p.BuyerId == buyerId)
                .OrderByDescending(p => p.PurchaseDate)
                .ToListAsync();
        }
    }
}