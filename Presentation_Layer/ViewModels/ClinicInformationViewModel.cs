namespace Presentation_Layer.ViewModels
{
    using Microsoft.AspNetCore.Http;
    using System.ComponentModel.DataAnnotations;

    public class ClinicInformationViewModel
    {
        public string? LogoUrl { get; set; }

        public IFormFile? Logo { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? About { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = null!;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$",
            ErrorMessage = "Please enter a valid Egyptian mobile number (e.g. 01012345678).")]
        public string PhoneNumber { get; set; } = null!;

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string? Email { get; set; }

        public List<ClinicWorkingHoursViewModel> WorkingHours { get; set; } = new();

        public bool IsClosed { get; set; }

        public string RowVersion { get; set; } = default!;
    }

}
