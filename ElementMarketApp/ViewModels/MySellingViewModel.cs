/*
 Author: Maxime Aubin
Purpose: view model for the My selling page, it holds the seller's active listings
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the "My Selling" page: the logged in seller's active listings</summary>
    public class MySellingViewModel
    {
        /// <summary>the seller's active listings, newest first</summary>
        public List<Listing> Listings { get; set; } = [];
    }
}
