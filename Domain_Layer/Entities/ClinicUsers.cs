using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class ClinicUsers : BaseEntity
    {
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;
        public int UserId { get; set; }
        public Users User { get; set; } = default!;
    }
}
