using Application_Layer.DTOs.DoctorDTOs;

namespace Application_Layer.Services_Implementations
{
    public class DoctorInformationDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public int Age { get; set; }
        public string FieldOfStudy { get; set; } = default!;
        public int ExperienceYears { get; set; }
        public decimal Cost { get; set; }
        public string About { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public List<DoctorWorkingHoursDTO> DoctorWorkingHours { get; set; } = default!;
    }
}