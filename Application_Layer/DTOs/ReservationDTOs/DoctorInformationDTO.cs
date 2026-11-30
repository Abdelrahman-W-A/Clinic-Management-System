using Application_Layer.DTOs.DoctorDTOs;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.ReservationDTOs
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

        public IEnumerable<DoctorWorkingHoursDTO>? DoctorWorkingHours { get; set; }

    }
}
