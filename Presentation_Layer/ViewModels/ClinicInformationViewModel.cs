namespace Presentation_Layer.ViewModels
{
    using Microsoft.AspNetCore.Http;
    using System.ComponentModel.DataAnnotations;

    public class ClinicInformationViewModel
    {
        public string? LogoUrl { get; set; }

        //public IFormFile? Logo { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = null!;

        [StringLength(500)]
        public string? About { get; set; }

        [Required]
        [StringLength(300)]
        public string Address { get; set; } = null!;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;

        [EmailAddress]
        public string? Email { get; set; }

        public List<ClinicWorkingHoursViewModel> WorkingHours { get; set; } = new();

        public bool IsClosed { get; set; }
    }

    public class ClinicWorkingHoursViewModel
    {
        public Domain_Layer.Common.DayOfWeek DayOfWeek { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? ClosedTime { get; set; }

    }
}
