using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class Clinic : BaseEntity
    {
        public int Code { get; set; }
        public string Name { get; set; } = default!;
        public string? LogoUrl { get; set; } = default!;
        public string? About { get; set; } = default!;
        public bool IsClosed { get; set; }
        public string? Address { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string Email { get; set; } = default!;
        public IEnumerable<ClinicWorkingHours>? ClinicWorkingHours { get; set; }
        public IEnumerable<ClinicDoctors>? ClinicDoctors { get; set; }
        public IEnumerable<ClinicPatient>? ClinicPatients { get; set; }
        public IEnumerable<ClinicReservation>? ClinicReservations { get; set; }
        public IEnumerable<ClinicUsers>? ClinicUsers { get; set; }
    }
}
