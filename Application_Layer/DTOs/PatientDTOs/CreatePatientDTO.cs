using Domain_Layer.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.PatientDTOs
{
    public class CreatePatientDTO
    {
        public string? PhotoUrl { get; set; }
        public string Name { get; set; } = default!;
        public DateOnly BirthDate { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
        public Gender Gender { get; set; }
    }
}
