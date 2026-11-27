using System;
using System.Collections.Generic;
using System.Text;

namespace Domain_Layer.Common
{
    public enum ReservationStatus
    {
        Pending = 1,
        Confirmed = 2,
        Running = 3,
        Completed = 4,
        Cancelled = 5
    }
}
