/*
 Author: Alessandra Mangune
Purpose: 
 */

using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.ListingPurchaseServices
{
    /// <summary>the request to buy froma listing</summary>
    public record PurchaseRequest(int ListingId, int Quantity);

    /// <summary>oerations for buyers.</summary>
    public interface IPurchaseService
    {
        /// <summary>buys from a listing</summary>
        Task<OperationResult<Purchase>> BuyAsync(string buyerId, int listingId, int quantity);

        /// <summary>buys from multiple listings (this is for the chemical forumla) either everything succeeds or nothing</summary>
        Task<OperationResult<List<Purchase>>> BuyManyAsync(string buyerId, IReadOnlyCollection<PurchaseRequest> requests);

        /// <summary>gets a buyer's purchases, newest first</summary>
        Task<List<Purchase>> GetPurchasesForBuyerAsync(string buyerId);
    }

    public class PurchaseService : ServiceBase, IPurchaseService
    {
        /// <summary>creates the service</summary>
        public PurchaseService(AppDbContext context) : base(context)
        {
        }

        /// <summary>buys one</summary>
        public async Task<OperationResult<Purchase>> BuyAsync(string buyerId, int listingId, int quantity)
        {
            var result = await BuyManyAsync(buyerId, [new PurchaseRequest(listingId, quantity)]);
            return result.Succeeded
                ? OperationResult<Purchase>.Success(result.Value![0])
                : OperationResult<Purchase>.Failure(result.Error!);
        }

        public async Task<OperationResult<List<Purchase>>> BuyManyAsync(string buyerId, IReadOnlyCollection<PurchaseRequest> requests)
        {
            if (requests.Count == 0 || requests.Any(r => r.Quantity <= 0))
            {
                return OperationResult<List<Purchase>>.Failure("Choose at least one unit to buy.");
            }

            Dictionary<int, int> wanted = requests.GroupBy(r => r.ListingId).ToDictionary(g => g.Key, g => g.Sum(r => r.Quantity));
            List<int> ids = wanted.Keys.ToList();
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

        /// <summary>get all the purhcases of the user, ordered by its purchase date</summary>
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