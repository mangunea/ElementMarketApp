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
        /// <summary>id of the signed in user, so their own chat messages can be told apart</summary>
        public string CurrentUserId { get; set; } = string.Empty;
        /// <summary>the messages on the listing's thread with the seller, oldest first</summary>
        public List<ChatMessage> Messages { get; set; } = [];

    }
}
