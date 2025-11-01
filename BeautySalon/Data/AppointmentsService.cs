using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class AppointmentsService
{
    public int Id { get; set; }

    public int? AppointmentId { get; set; }

    public int? ServiceId { get; set; }

    public int? Quantity { get; set; }

    public virtual Appointment? Appointment { get; set; }

    public virtual Service? Service { get; set; }
}
