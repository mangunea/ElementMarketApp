/*
Author: Maxime Aubin
Purpose: the model for when making a listing it defines what it should have and what it can do (remove)
 */

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; 

namespace ElementMarketApp.Models
{
    /// <summary>an offer to sell some units of one element at a price</summary>
    public class Listing
    {
        /// <summary>[rimary key</summary>
        public int Id { get; set; }
        /// <summary>idenentity of seller</summary>
        [Required]
        public string SellerId { get; set; } = string.Empty;
        /// <summary>the seller</summary>
        public User? Seller { get; set; }
        /// <summary>atomic nymber</summary>
        public int ElementId { get; set; }
        /// <summary>the element sold</summary>
        public Element? Element { get; set; }
        /// <summary>how much they are selling</summary>
        public int AvailableQuantity { get; set; }
        /// <summary>price per one</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerUnit { get; set; }
        /// <summary>the date it was created</summary>
        public DateTime ListingDate { get; set; }
        /// <summary>false if sold out</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>removes the units that were sold and deactivates the listing when none are left</summary>
        /// <param name="amount">number of units sold, it must be above zero and no more than the quantity available</param>
        /// <exception cref="ArgumentOutOfRangeException">thrown when the amount is zero, negative, or more than is available</exception>
        public void Remove(int amount)
        {
            if (amount <= 0 || amount > AvailableQuantity)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            AvailableQuantity -= amount;
            if (AvailableQuantity == 0)
            {
                IsActive = false;
            }
        }
    }
}
