using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.ReservationDTOs
{
    public class PatientReservationDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
    }
}
