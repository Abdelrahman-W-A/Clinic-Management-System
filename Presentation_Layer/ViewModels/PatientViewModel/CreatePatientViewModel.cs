using Application_Layer.CutomedAttributes;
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
        [Required]
        [RegularExpression(
          @"^01[0125][0-9]{8}$",
          ErrorMessage = "Please enter a valid Egyptian phone number (e.g. 01012345678).")]

        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        [GreaterThanProperty(
            nameof(BirthDate),
            ErrorMessage = "Clinic joining date must be after the doctor's birth date.")]
        public DateOnly ClinicJoiningDate { get; set; }

        [Required(ErrorMessage = "Please select the patient's gender.")]
        public Gender Gender { get; set; }
    }
}
