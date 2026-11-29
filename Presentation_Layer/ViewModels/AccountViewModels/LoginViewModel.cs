using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        public int Id { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = default!;

        public bool RememberMe { get; set; }
    }
}
