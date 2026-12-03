using Domain_Layer.Common;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class UpdateDoctorDTO
    {
        public string? PictureUrl { get; set; } = default!;
        public IFormFile? Image { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string About { get; set; } = default!;
        public int ExperienceYears { get; set; }
        public List<DoctorWorkingHoursDTO> WorkingHours { get; set; } = new();
        public DateOnly BirthDate { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public decimal Cost { get; set; } = default!;
        public bool IsActive { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public Gender Gender { get; set; }

    }
}
