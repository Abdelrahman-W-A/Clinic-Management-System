using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class ClinicReservation : BaseEntity
    {
        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = default!;

        public int ReservationId { get; set; }
        public Reservation Reservation { get; set; } = default!;
    }
}
