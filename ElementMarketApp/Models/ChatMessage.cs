/*
 Author: Alessandra Mangune
Purpose: 
 */

namespace ElementMarketApp.Models
{
    public class ChatMessage
    {

        public int Id { get; set; }
        //the main converssation is about the listing
        public int ListingId { get; set; }
        //type model listing.cs
        public Listing? Listing { get; set; }
        //the sender of the message
        public required string BuyerId { get; set; } = string.Empty;
        public User? Sender { get; set; }
        //the message sent
        public required string Message { get; set; } = string.Empty;
        //the time it was sent at
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

    }
}
