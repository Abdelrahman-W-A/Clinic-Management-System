
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;

namespace Presentation_Layer.ViewModels.AccountViewModels
{
    public class CreateAccountViewModel
    {

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
        @"^01[0125][0-9]{8}$",
        ErrorMessage = "Please enter a valid Egyptian phone number (e.g. 01012345678).")]
        public string PhoneNumber { get; set; } = default!;

    }
}
