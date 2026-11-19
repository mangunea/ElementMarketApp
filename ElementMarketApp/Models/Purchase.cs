//Writen by Maxime Aubin
//Model for the Listing table in the database. This class is used to represent a listing of an element for sale in the marketplace.

namespace ElementMarketApp.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ElementId { get; set; }
        public int Quantity { get; set; }
        public int TotalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }

    }
}