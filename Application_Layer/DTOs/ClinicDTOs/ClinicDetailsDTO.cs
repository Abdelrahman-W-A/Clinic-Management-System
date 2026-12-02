using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.ClinicDTOs
{
    public class ClinicDetailsDTO 
    {
        public string Name { get; set; } = default!;
        public string? LogoUrl { get; set; } = default!;
        public string? About { get; set; } = default!;
        public bool IsClosed { get; set; }
        public string? Address { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public IEnumerable<ClinicWorkingHours>? ClinicWorkingHours { get; set; }

        public byte[] RowVersion { get; set; } = default!;
    }
}
