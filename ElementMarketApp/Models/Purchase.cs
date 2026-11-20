//Writen by Maxime Aubin
//Model for the Listing table in the database. This class is used to represent a listing of an element for sale in the marketplace.

namespace ElementMarketApp.Models
{
    public class Purchase
    {
        public required int Id { get; set; }
        public required int UserId { get; set; }
        public required int ElementId { get; set; }
        public required int Quantity { get; set; }
        public required int TotalPrice { get; set; }
        public required DateTime PurchaseDate { get; set; }

    }
}