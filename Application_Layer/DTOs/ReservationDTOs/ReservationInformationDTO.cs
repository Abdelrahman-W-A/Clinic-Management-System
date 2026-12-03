using Domain_Layer.Common;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Application_Layer.DTOs.ReservationDTOs
{
    public class ReservationInformationDTO
    {
        public int Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public ReservationStatus Status { get; set; }
        public decimal Cost { get; set; }

        public bool IsCancelled { get; set; }

        public string? Notes { get; set; }

        public int PatientId { get; set; }
        public string PatientName { get; set; } = default!;

        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = default!;
    }
}
