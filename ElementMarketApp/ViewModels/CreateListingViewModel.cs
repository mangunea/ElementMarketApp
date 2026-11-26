/*
 Author: Alessandra Mangune
Purpose: the sell form
 */

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the sell form</summary>
    public class CreateListingViewModel
    {
        /// <summary>chosen element</summary>
        [Required]
        [Display(Name = "Element")]
        public int AtomicNum { get; set; } = 1;

        /// <summary>the price of a unit</summary>
        [Required]
        [Display(Name = "Price per unit")]
        [Range(0.01, 10000000)]
        public int PricePerUnit { get; set; }

        /// <summary>how much are availablet</summary>
        [Required]
        [Display(Name = "Quantity")]
        [Range(1, 10000000)]
        public int AvailableQuantity { get; set; } = 1;

        /// <summary>elements to choose in a drop down</summary>
        public List<SelectListItem> Elements { get; set; } = new();
    }
}
