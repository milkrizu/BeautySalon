using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Review
{
    public int ReviewId { get; set; }

    public int? AppointmentId { get; set; }

    public int? ClientId { get; set; }

    public int? EmployeeId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Appointment? Appointment { get; set; }

    public virtual Client? Client { get; set; }

    public virtual Employee? Employee { get; set; }
}
