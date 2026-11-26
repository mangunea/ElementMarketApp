/*
 Author: Alessandra Mangune
Purpose: shows the details page of a certain listing
 */

using ElementMarketApp.Models;

/// <summary>the listing details page</summary>
namespace ElementMarketApp.ViewModels
{
    public class ListingDetailsViewModel
    {
        /// <summary>the listing</summary>
        public Listing Listing { get; set; } = null!;
        /// <summary>make sure the user logs in</summary>
        public bool IsAuthenticated { get; set; }
        /// <summary>true when the user is the seller</summary>
        public bool IsOwner { get; set; }

    }
}
