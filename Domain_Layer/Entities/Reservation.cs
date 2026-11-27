using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Domain_Layer.Entities
{
    public class Reservation : BaseEntity
    {
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public Common.ReservationStatus Status { get; set; }
        public string? Notes { get; set; }
        public decimal Cost { get; set; }

        [ForeignKey(nameof(Patient))]
        public int PatientId { get; set; }

        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }
        
        public Patient Patient { get; set; } = default!;
        public Doctor Doctor { get; set; } = default!;

        public IEnumerable<ClinicReservation> ClinicReservations { get; set; } = default!;
    }
}
