
using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.ViewModels.AccountViewModels
{
    public class EditAccountViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public string RowVersion { get; set; } = default!;
        [Required]
        [RegularExpression(
        @"^01[0125][0-9]{8}$",
        ErrorMessage = "Please enter a valid Egyptian phone number (e.g. 01012345678).")]
        public string PhoneNumber { get; set; } = default!;

    }
}
