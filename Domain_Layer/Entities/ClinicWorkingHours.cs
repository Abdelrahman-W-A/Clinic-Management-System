using Domain_Layer.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Entities
{
    public class ClinicWorkingHours : BaseEntity
    {
        public int ClinicId { get; set; }
        public Common.DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
        public bool IsClosed { get; set; }
    }
}
