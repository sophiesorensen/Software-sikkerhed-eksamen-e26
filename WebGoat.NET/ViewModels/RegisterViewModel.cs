using System.ComponentModel.DataAnnotations;

#pragma warning disable CS8618 // Non-nullable field is uninitialized. Consider declaring as nullable.
namespace WebGoatCore.ViewModels
{
    public class RegisterViewModel
    {
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Brugernavn must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9_]+$", ErrorMessage = "Brugernavn can only contain letters, numbers, and underscores." )]
        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter your user name")]
        public string Username { get; set; }

        [StringLength(254, MinimumLength = 5, ErrorMessage = "E-mail must be between 5 and 254 characters.")]
        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Please enter your company email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9 /'%&.]+$", ErrorMessage = "Company name can only contain letters, numbers, spaces, and the following characters: /'%&.")]
        [Display(Name = "Company Name")]
        [Required(ErrorMessage = "Please enter your company name")]
        public string CompanyName { get; set; }

        [StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "The password and confirmation password do not match")]
        public string ConfirmedPassword { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Address must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9 .,/-]+$", ErrorMessage = "Address can only contain letters, numbers, spaces, and the following characters: /'%&.")]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "City must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ '-]+$", ErrorMessage = "City can only contain letters, spaces, and hyphens.")]
        [Display(Name = "City")]
        public string? City { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Region/State must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ '-]+$", ErrorMessage = "Region/State can only contain letters, spaces, and hyphens.")]
        [Display(Name = "Region/State")]
        public string? Region { get; set; }

        [StringLength(4, MinimumLength = 4, ErrorMessage = "Postal code must be exactly 4 characters long.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Postal code can only contain numbers.")]
        [Display(Name = "Postal Code")]
        [DataType(DataType.PostalCode)]
        public string? PostalCode { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Country must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ '-]+$", ErrorMessage = "Country can only contain letters, spaces, and hyphens.")]
        [Display(Name = "Country")]
        public string? Country { get; set; }
    }
}