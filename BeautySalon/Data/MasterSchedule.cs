using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class MasterSchedule
{
    public int ScheduleId { get; set; }

    public int? EmployeeId { get; set; }

    public DateOnly SlotDate { get; set; }

    public string SlotTime { get; set; } = null!;

    public bool? IsBooked { get; set; }

    public virtual Employee? Employee { get; set; }
}
