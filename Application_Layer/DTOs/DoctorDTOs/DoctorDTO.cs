using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.DoctorDTOs
{
    public class DoctorDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string FieldOfStudy { get; set; } = default!;
        public string Experience { get; set; } = default!;
        public string JoinedClinic { get; set; } = default!;
        public decimal Cost { get; set; } = default!;
        public bool Status { get; set; }

    }
}
