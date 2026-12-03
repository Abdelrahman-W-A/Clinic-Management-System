using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain_Layer.Entities
{
    public class Patient : BaseEntity
    {
        public string? PhotoUrl { get; set; }
        public string Name { get; set; } = default!;
        public DateOnly BirthDate { get; set; }
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public DateOnly ClinicJoiningDate { get; set; }
        public Gender Gender { get; set; }
        public IEnumerable<ClinicPatient> ClinicPatients { get; set; } = default!;

    }
}
