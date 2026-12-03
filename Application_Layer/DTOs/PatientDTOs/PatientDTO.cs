using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.PatientDTOs
{
    public class PatientDTO
    {
        public int Id { get; set; }
        public string? PhotoUrl { get; set; }
        public string Name { get; set; } = default!;
        public DateOnly BirthDate { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public int Age { get; set; }
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
        public byte[] RowVersion { get; set; } = default!;
        public Gender Gender { get; set; }
    }
}
