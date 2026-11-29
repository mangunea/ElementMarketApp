/*
 Author: Maxime Aubin
Purpose: view model for the login form
 */

using System.ComponentModel.DataAnnotations;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the login form</summary>
    public class LoginViewModel
    {
        /// <summary>email the user signs in with</summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>password of the account</summary>
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        /// <summary>true if the user wants to stay logged in after closing the browser</summary>
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
