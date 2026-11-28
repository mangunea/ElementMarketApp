/*
 Author: Alessandra Mangune
Purpose: 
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
        Task<List<Element>> GetAllAsync();
        /// <summary>finds an element by the atomic number</summary>
        Task<Element?> FindByAtomicNumberAsync(int atomicNumber);
        /// <summary>gets active listings for an element where the cheapest is shown first</summary>
        Task<List<Listing>> GetListingsForElementAsync(int atomicNumber);
        /// <summary>gets one listing with its element and seller</summary>
        Task<Listing?> GetListingAsync(int listingId);
        /// <summary>gets the chat messages on a listing's thread with the seller, oldest first</summary>
        Task<List<ChatMessage>> GetMessagesForListingAsync(int listingId);
    }

    /// <summary>creates the service.</summary>
    public class ElementSearchService(AppDbContext context) : ServiceBase(context), IElementSearchService
    {
        public Task<List<Element>> GetAllAsync() => _context.Elements.OrderBy(e => e.AtomicNum).ToListAsync();
        public Task<Element?> FindByAtomicNumberAsync(int atomicNumber) => _context.Elements.FirstOrDefaultAsync(e => e.AtomicNum == atomicNumber);
        //sort decimals in memory
        public async Task<List<Listing>> GetListingsForElementAsync(int atomicNumber)
        {
            List<Listing> listings = await _context.Listings
            .Include(l => l.Seller)
            .Where(l => l.ElementId == atomicNumber && l.IsActive)
            .ToListAsync();
            return listings.OrderBy(l => l.PricePerUnit).ThenBy(l => l.ListingDate).ToList();
        }
        public Task<Listing?> GetListingAsync(int listingId)
        {
            return _context.Listings
                .Include(l => l.Element)
                .Include(l => l.Seller)
                .FirstOrDefaultAsync(l => l.Id == listingId);
        }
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
