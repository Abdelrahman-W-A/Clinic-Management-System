using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class DoctorWorkingHours : BaseEntity
    {
        public int DoctorId { get; set; }
        public Common.DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
