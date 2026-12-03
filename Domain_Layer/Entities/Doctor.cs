using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class Doctor : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? PhotoUrl { get; set; }
        public DateOnly BirthDate { get; set; }
        public int ExperienceYears { get; set; }
        public string FieldOfStudy { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
        public decimal Cost { get; set; }
        public bool IsActive { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string About { get; set; } = default!;
        public Gender Gender { get; set; }
        public IEnumerable<DoctorWorkingHours>? DoctorWorkingHours { get; set; }
        public IEnumerable<ClinicDoctors>? ClinicDoctors { get; set; }
    }
}
