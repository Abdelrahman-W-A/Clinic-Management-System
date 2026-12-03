using Domain_Layer.Common;
using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.ViewModels.PatientViewModel
{
    public class UpdatePatientViewModel
    {
        public int Id { get; set; }
        public string? PhotoUrl { get; set; }

        public IFormFile? Photo { get; set; }

        [Required]
        public string Name { get; set; } = default!;

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string PhoneNumber { get; set; } = default!;

        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public DateOnly ClinicJoiningDate { get; set; }
        public string RowVersion { get; set; } = default!;

        [Required(ErrorMessage = "Please select the patient's gender.")]
        public Gender Gender { get; set; }

    }
}
