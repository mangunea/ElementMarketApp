using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services
{
    /// <summary>operations for sellers</summary>
    public interface IListingService
    {
        /// <summary>creates a listing after validating</summary>
        Task<OperationResult<Listing>> CreateListingAsync(string sellerID, int atomicNumber, decimal unitPrice, int quantity);
        /// <summary>get all the active listings of the seller</summary>
        Task<List<Listing>> GetActiveListingForSellerAsync(string sellerId);
        /// <summary>let the seller remove their listing</summary>
        Task<OperationResult> DeleteListingAsync(int listingId, string sellerId);
    }


}
