using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class DoctorDetailsDTO
    {
        public string Code { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string About { get; set; } = default!;
        public IEnumerable<DoctorWorkingHoursDTO> WorkingHours { get; set; }
            = new List<DoctorWorkingHoursDTO>(); public string BirthDate { get; set; } = default!;
        public string Age { get; set; } = default!;
        public string ClinicJoiningDate { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public string Cost { get; set; } = default!;
        public bool IsActive { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public Gender Gender { get; set; }
    }
}
