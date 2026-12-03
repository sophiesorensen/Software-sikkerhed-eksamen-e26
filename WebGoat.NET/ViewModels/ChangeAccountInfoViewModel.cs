using System.ComponentModel.DataAnnotations;

namespace WebGoatCore.ViewModels
{
    public class ChangeAccountInfoViewModel
    {
        [Required]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Company name must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9 /'%&.]+$", ErrorMessage = "Company name can only contain letters, numbers, spaces, and the following characters: /'%&.")]
        [Display(Name = "Company Name")]
        public string? CompanyName { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "Contact title must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-ZæøåÆØÅ0-9_ -]+$", ErrorMessage = "Contact title can only contain letters, numbers, spaces, and underscores.")]
        [Display(Name = "Contact Title")]
        public string? ContactTitle { get; set; }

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


        public bool UpdatedSucessfully { get; set; }
    }
}
