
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
        public string PhoneNumber { get; set; } = default!;

    }
}
