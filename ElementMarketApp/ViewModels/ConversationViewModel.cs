/*
Author: Maxime Aubin
Purpose: view model for one entry of the chat inbox, a summary of a conversation about a listing
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>one conversation in the signed in user's inbox, about one listing</summary>
    public class ConversationViewModel
    {
        /// <summary>id of the listing the conversation is about</summary>
        public int ListingId { get; set; }
        /// <summary>the listing the conversation is about</summary>
        public Listing Listing { get; set; } = null!;
        /// <summary>name of the other person in the conversation</summary>
        public string OtherUserName { get; set; } = string.Empty;
        /// <summary>text of the most recent message on the thread</summary>
        public string LastMessage { get; set; } = string.Empty;
        /// <summary>when the most recent message was sent</summary>
        public DateTime LastMessageAt { get; set; }
    }
}
