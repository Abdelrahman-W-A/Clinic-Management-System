using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class UpdateDoctorDTO
    {
        public string PictureUrl { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string About { get; set; } = default!;
        public IEnumerable<DoctorWorkingHoursDTO> WorkingHours { get; set; } = default!;
        public DateOnly BirthDate { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public decimal Cost { get; set; } = default!;
        public bool IsActive { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
    }
}
