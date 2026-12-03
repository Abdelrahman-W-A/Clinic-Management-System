using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.DTOs.ReservationDTOs
{
    public class AvailableTimeSlotDTO
    {
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

    }
}
