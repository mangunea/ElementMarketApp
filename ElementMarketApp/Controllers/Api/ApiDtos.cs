/*
 Author: Maxime Aubin
Purpose: request/response shapes for the API so EF navigation properties are never serialized
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>element data sent to and from the API.</summary>
    public record ElementDto(int AtomicNum, string Symbol, string ElementName, decimal Mass, decimal MinPrice, decimal MaxPrice)
    {
        public static ElementDto From(Element e) => new(e.AtomicNum, e.Symbol, e.ElementName, e.Mass, e.MinPrice, e.MaxPrice);
    }

    /// <summary>listing data sent to and from the API.</summary>
    public record ListingDto(
        int Id,
        string SellerId,
        string? SellerName,
        int ElementId,
        string? Symbol,
        string? ElementName,
        int AvailableQuantity,
        decimal PricePerUnit,
        DateTime ListingDate,
        bool IsActive)
    {
        public static ListingDto From(Listing l) => new(
            l.Id,
            l.SellerId,
            l.Seller?.Name,
            l.ElementId,
            l.Element?.Symbol,
            l.Element?.ElementName,
            l.AvailableQuantity,
            l.PricePerUnit,
            l.ListingDate,
            l.IsActive);
    }

    /// <summary>body for POST /api/listings. ElementId is the atomic number of the element being sold.</summary>
    public record CreateListingRequest(int ElementId, decimal PricePerUnit, int Quantity);

    /// <summary>purchase data sent to and from the API.</summary>
    public record PurchaseDto(
        int Id,
        string SellerId,
        string? SellerName,
        int ElementId,
        string? Symbol,
        string? ElementName,
        int Quantity,
        decimal PricePerUnit,
        decimal TotalPrice,
        DateTime PurchaseDate)
    {
        public static PurchaseDto From(Purchase p) => new(
            p.Id,
            p.SellerId,
            p.Seller?.Name,
            p.ElementId,
            p.Element?.Symbol,
            p.Element?.ElementName,
            p.Quantity,
            p.PricePerUnit,
            p.TotalPrice,
            p.PurchaseDate);
    }

    /// <summary>chat message sent to and from the API.</summary>
    public record ChatMessageDto(int Id, int ListingId, string SenderId, string? SenderName, string Message, DateTime SentAt)
    {
        public static ChatMessageDto From(ChatMessage m) => new(m.Id, m.ListingId, m.BuyerId, m.Sender?.Name, m.Message, m.SentAt);
    }

    /// <summary>body for POST /api/chat/{listingId}.</summary>
    public record SendMessageRequest(string Message);
}
