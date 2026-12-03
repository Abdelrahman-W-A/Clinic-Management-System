using Application_Layer.CutomedAttributes;
using Domain_Layer.Common;
using Domain_Layer.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class UpdateDoctorDTO
    {
        public string? PictureUrl { get; set; } = default!;
        public IFormFile? Image { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string About { get; set; } = default!;

        [Range(0, 100, ErrorMessage = "Experience years must be between 0 and 100.")]
        public int ExperienceYears { get; set; }
        public List<DoctorWorkingHoursDTO> WorkingHours { get; set; } = new();
        public DateOnly BirthDate { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public DateTime CreatedAt { get; set; }

        [Range(0, 5000, ErrorMessage = "Cost must be between 0 and 5000.")]

        public decimal Cost { get; set; } = default!;
        public bool IsActive { get; set; }

        [Required]
        [RegularExpression(
          @"^01[0125][0-9]{8}$",
          ErrorMessage = "Please enter a valid Egyptian phone number (e.g. 01012345678).")]
        public string PhoneNumber { get; set; } = default!;

        [Required]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = default!;

        [GreaterThanProperty(
            nameof(BirthDate),
            ErrorMessage = "Clinic joining date must be after the doctor's birth date.")]
        public DateOnly ClinicJoiningDate { get; set; }
        public byte[] RowVersion { get; set; } = [];
        public Gender Gender { get; set; }

    }
}
