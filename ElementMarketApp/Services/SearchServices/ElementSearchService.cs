/*
 Author: Alessandra Mangune
Purpose: the business logic for searching: finding elements, the listings that sell them, and the chat messages on a listing
*/

using ElementMarketApp.Models;
using ElementMarketApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services.SearchServices
{
    /// <summary>readonly for buyers</summary>
    public interface IElementSearchService
    {
        /// <summary>gets all elements in a list which is sorted by the atomic number</summary>
        /// <returns>every element, ordered by atomic number</returns>
        Task<List<Element>> GetAllAsync();

        /// <summary>finds an element by the atomic number</summary>
        /// <param name="atomicNumber">atomic number to look for</param>
        /// <returns>the element, or null if no element has that atomic number</returns>
        Task<Element?> FindByAtomicNumberAsync(int atomicNumber);

        /// <summary>gets active listings for an element where the cheapest is shown first</summary>
        /// <param name="atomicNumber">atomic number of the element</param>
        /// <returns>the active listings that sell the element, cheapest first, with their sellers loaded</returns>
        Task<List<Listing>> GetListingsForElementAsync(int atomicNumber);

        /// <summary>gets one listing with its element and seller</summary>
        /// <param name="listingId">id of the listing</param>
        /// <returns>the listing, or null if it does not exist</returns>
        Task<Listing?> GetListingAsync(int listingId);

        /// <summary>gets the chat messages on a listing's thread with the seller, oldest first</summary>
        /// <param name="listingId">id of the listing</param>
        /// <returns>the messages on the listing, oldest first, with their senders loaded</returns>
        Task<List<ChatMessage>> GetMessagesForListingAsync(int listingId);
    }

    /// <summary>the business logic for searching, it only reads data</summary>
    /// <param name="context">database context used to read elements, listings and messages</param>
    public class ElementSearchService(AppDbContext context) : ServiceBase(context), IElementSearchService
    {
        /// <summary>gets all elements in a list which is sorted by the atomic number</summary>
        /// <returns>every element, ordered by atomic number</returns>
        public Task<List<Element>> GetAllAsync() => _context.Elements.OrderBy(e => e.AtomicNum).ToListAsync();

        /// <summary>finds an element by the atomic number</summary>
        /// <param name="atomicNumber">atomic number to look for</param>
        /// <returns>the element, or null if no element has that atomic number</returns>
        public Task<Element?> FindByAtomicNumberAsync(int atomicNumber) => _context.Elements.FirstOrDefaultAsync(e => e.AtomicNum == atomicNumber);

        /// <summary>gets active listings for an element where the cheapest is shown first, the sorting is done in memory because SQLite cannot sort decimals</summary>
        /// <param name="atomicNumber">atomic number of the element</param>
        /// <returns>the active listings that sell the element, cheapest first, with their sellers loaded</returns>
        public async Task<List<Listing>> GetListingsForElementAsync(int atomicNumber)
        {
            List<Listing> listings = await _context.Listings
            .Include(l => l.Seller)
            .Where(l => l.ElementId == atomicNumber && l.IsActive)
            .ToListAsync();
            return listings.OrderBy(l => l.PricePerUnit).ThenBy(l => l.ListingDate).ToList();
        }

        /// <summary>gets one listing with its element and seller</summary>
        /// <param name="listingId">id of the listing</param>
        /// <returns>the listing, or null if it does not exist</returns>
        public Task<Listing?> GetListingAsync(int listingId)
        {
            return _context.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .FirstOrDefaultAsync(l => l.Id == listingId);
        }

        /// <summary>gets the chat messages on a listing's thread with the seller, oldest first</summary>
        /// <param name="listingId">id of the listing</param>
        /// <returns>the messages on the listing, oldest first, with their senders loaded</returns>
        public Task<List<ChatMessage>> GetMessagesForListingAsync(int listingId)
        {
            return _context.ChatMessages
                .Include(m => m.Sender)
                .Where(m => m.ListingId == listingId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
    }
}
