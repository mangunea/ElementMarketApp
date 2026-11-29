/*
 Author: Maxime Aubin
Purpose: view model for the My purchases page, it holds the buyer's purchases
 */

using ElementMarketApp.Models;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the purchases page: everything the logged in buyer has bought</summary>
    public class PurchaseIndexViewModel
    {
        /// <summary>the buyer's purchases, newest first</summary>
        public List<Purchase> Purchases { get; set; } = [];
    }
}
