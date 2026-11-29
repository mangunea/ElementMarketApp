/*
 Author: Maxime Aubin
Purpose: view model for the registration form
 */

using System.ComponentModel.DataAnnotations;

namespace ElementMarketApp.ViewModels
{
    /// <summary>the registration form</summary>
    public class RegisterViewModel
    {
        /// <summary>name shown to other users</summary>
        [Required]
        [Display(Name = "Display name")]
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>email the user will sign in with</summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>password for the new account, at least 6 characters</summary>
        [Required]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "The password must be at least 6 characters long.")]
        public string Password { get; set; } = string.Empty;

        /// <summary>the password typed a second time, it must match the password</summary>
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
