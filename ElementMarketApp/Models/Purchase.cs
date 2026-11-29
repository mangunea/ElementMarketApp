//Writen by Maxime Aubin
//Model for the Listing table in the database. This class is used to represent a listing of an element for sale in the marketplace.

using System.ComponentModel.DataAnnotations.Schema;

namespace ElementMarketApp.Models
{
    /// <summary>one purchase made by a buyer from a seller</summary>
    public class Purchase
    {
        /// <summary>primary key</summary>
        public int Id { get; set; }
        /// <summary>buyer id</summary>
        public string BuyerId { get; set; } = string.Empty;
        /// <summary>the buyer</summary>
        public User? Buyer { get; set; }
        /// <summary>seller id</summary>
        public string SellerId { get; set; } = string.Empty;
        /// <summary>the seller</summary>
        public User? Seller { get; set; }
        /// <summary>the atomic number of the element they bought </summary>
        public int ElementId { get; set; }
        /// <summary> the element they bought</summary>
        public Element? Element { get; set; }
        /// <summary>how much they bought</summary>
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        /// <summary>price per unit</summary>
        public decimal PricePerUnit { get; set; }
        /// <summary>the time it was purchased at</summary>
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
        /// <summary>total price calculated but not stored </summary>
        [NotMapped]
        public decimal TotalPrice => PricePerUnit * Quantity;
    }
}