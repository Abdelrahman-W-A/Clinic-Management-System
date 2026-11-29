using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.ViewModels.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; } = default!;
    }
}
