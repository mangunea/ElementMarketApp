/*
 Author: Maxime Aubin
Purpose: view model for the chat page showing the message thread on a listing
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the chat page for one listing's thread</summary>
    public class ChatViewModel
    {
        /// <summary>the listing the conversation is about</summary>
        public Listing Listing { get; set; } = null!;
        /// <summary>the messages on the thread, oldest first</summary>
        public List<ChatMessage> Messages { get; set; } = new();
        /// <summary>id of the signed in user, so their own messages can be told apart</summary>
        public string CurrentUserId { get; set; } = string.Empty;
        /// <summary>make sure the user logs in</summary>
        public bool IsAuthenticated { get; set; }
    }
}
