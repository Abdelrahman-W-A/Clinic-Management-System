using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class CreateDoctorDTO
    {
        public string Name { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public DateOnly BirthDate { get; set; }
        public int ExperienceYears { get; set; }
        public string FieldOfStudy { get; set; } = default!;
        public decimal Cost { get; set; }
        public bool IsActive { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public IEnumerable<DoctorWorkingHours>? DoctorWorkingHours { get; set; }
        public IEnumerable<ClinicDoctors>? ClinicDoctors { get; set; }
        public DateOnly ClinicJoiningDate { get; set; }
    }
}
