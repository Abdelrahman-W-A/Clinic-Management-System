using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class ClinicDoctors : BaseEntity
    {
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;
    }
}
