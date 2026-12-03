using Domain_Layer.Common;
using System.ComponentModel.DataAnnotations;

namespace Presentation_Layer.ViewModels.PatientViewModel
{
    public class CreatePatientViewModel
    {
        public string? PhotoUrl { get; set; }
        public IFormFile? Photo { get; set; }
        public string Name { get; set; } = default!;
        public DateOnly BirthDate { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }

        [Required(ErrorMessage = "Please select the patient's gender.")]
        public Gender Gender { get; set; }
    }
}
