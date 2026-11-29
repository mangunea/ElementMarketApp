/*
 Author: Alessandra Mangune
Purpose: the model for one chat message between a buyer and a seller about a listing
 */

namespace ElementMarketApp.Models
{
    /// <summary>one chat message about a listing</summary>
    public class ChatMessage
    {
        /// <summary>primary key, it grows over time so it is used to ask for only the newer messages</summary>
        public int Id { get; set; }
        /// <summary>id of the listing the conversation is about</summary>
        public int ListingId { get; set; }
        /// <summary>the listing the conversation is about</summary>
        public Listing? Listing { get; set; }
        /// <summary>id of the user who sent the message, the buyer or the seller</summary>
        public required string BuyerId { get; set; } = string.Empty;
        /// <summary>the user who sent the message</summary>
        public User? Sender { get; set; }
        /// <summary>the text of the message</summary>
        public required string Message { get; set; } = string.Empty;
        /// <summary>the time the message was sent at</summary>
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

    }
}
