using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class ClinicPatient : BaseEntity
    {
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
    }
}
