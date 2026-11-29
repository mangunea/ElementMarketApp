/*
 Author: Maxime Aubin
Purpose: request/response shapes for the API so EF navigation properties are never serialized
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.Controllers.Api
{
    /// <summary>element data sent to and from the API</summary>
    /// <param name="AtomicNum">atomic number of the element</param>
    /// <param name="Symbol">chemical symbol of the element</param>
    /// <param name="ElementName">name of the element</param>
    /// <param name="Mass">atomic mass of the element</param>
    /// <param name="MinPrice">lowest price a seller may ask for the element</param>
    /// <param name="MaxPrice">highest price a seller may ask for the element</param>
    public record ElementDto(int AtomicNum, string Symbol, string ElementName, decimal Mass, decimal MinPrice, decimal MaxPrice)
    {
        /// <summary>copies an element into its API shape</summary>
        /// <param name="e">the element to copy</param>
        /// <returns>the element data without any navigation properties</returns>
        public static ElementDto From(Element e) => new(e.AtomicNum, e.Symbol, e.ElementName, e.Mass, e.MinPrice, e.MaxPrice);
    }

    /// <summary>listing data sent to and from the API</summary>
    /// <param name="Id">id of the listing</param>
    /// <param name="SellerId">id of the user selling the element</param>
    /// <param name="SellerName">display name of the seller, if loaded</param>
    /// <param name="ElementId">atomic number of the element being sold</param>
    /// <param name="Symbol">chemical symbol of the element, if loaded</param>
    /// <param name="ElementName">name of the element, if loaded</param>
    /// <param name="AvailableQuantity">number of units still for sale</param>
    /// <param name="PricePerUnit">price of one unit</param>
    /// <param name="ListingDate">date the listing was created</param>
    /// <param name="IsActive">true while the listing is still for sale</param>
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
        /// <summary>copies a listing into its API shape</summary>
        /// <param name="l">the listing to copy, with its seller and element loaded if their names are wanted</param>
        /// <returns>the listing data without any navigation properties</returns>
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

    /// <summary>body for POST /api/listings, ElementId is the atomic number of the element being sold</summary>
    /// <param name="ElementId">atomic number of the element being sold</param>
    /// <param name="PricePerUnit">price the seller asks for one unit</param>
    /// <param name="Quantity">number of units the seller has</param>
    public record CreateListingRequest(int ElementId, decimal PricePerUnit, int Quantity);

    /// <summary>purchase data sent to and from the API</summary>
    /// <param name="Id">id of the purchase</param>
    /// <param name="SellerId">id of the user who sold the element</param>
    /// <param name="SellerName">display name of the seller, if loaded</param>
    /// <param name="ElementId">atomic number of the element bought</param>
    /// <param name="Symbol">chemical symbol of the element, if loaded</param>
    /// <param name="ElementName">name of the element, if loaded</param>
    /// <param name="Quantity">number of units bought</param>
    /// <param name="PricePerUnit">price of one unit at the time of the purchase</param>
    /// <param name="TotalPrice">price of all the units together</param>
    /// <param name="PurchaseDate">date of the purchase</param>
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
        /// <summary>copies a purchase into its API shape</summary>
        /// <param name="p">the purchase to copy, with its seller and element loaded if their names are wanted</param>
        /// <returns>the purchase data without any navigation properties</returns>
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

    /// <summary>chat message sent to and from the API</summary>
    /// <param name="Id">id of the message</param>
    /// <param name="ListingId">id of the listing the conversation is about</param>
    /// <param name="SenderId">id of the user the message is attributed to</param>
    /// <param name="SenderName">display name of that user, if loaded</param>
    /// <param name="Message">text of the message</param>
    /// <param name="SentAt">time the message was sent</param>
    public record ChatMessageDto(int Id, int ListingId, string SenderId, string? SenderName, string Message, DateTime SentAt)
    {
        /// <summary>copies a chat message into its API shape</summary>
        /// <param name="m">the message to copy, with its sender loaded if the name is wanted</param>
        /// <returns>the message data without any navigation properties</returns>
        public static ChatMessageDto From(ChatMessage m) => new(m.Id, m.ListingId, m.BuyerId, m.Sender?.Name, m.Message, m.SentAt);
    }

    /// <summary>body for POST /api/chat/{listingId}</summary>
    /// <param name="Message">text of the message to send</param>
    public record SendMessageRequest(string Message);
}
