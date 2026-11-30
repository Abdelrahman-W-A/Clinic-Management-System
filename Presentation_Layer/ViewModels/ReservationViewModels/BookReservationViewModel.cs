using Domain_Layer.Common;
using Domain_Layer.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation_Layer.ViewModels.ReservationViewModels
{
    public class BookReservationViewModel
    {
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public ReservationStatus Status { get; set; }
        public string? Notes { get; set; }
        public int DoctorId { get; set; }
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string PatientName { get; set; } = default!;
    }
}
