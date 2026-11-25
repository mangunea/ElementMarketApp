using ElementMarketApp.Data;
using ElementMarketApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ElementMarketApp.Services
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

    
        }
    