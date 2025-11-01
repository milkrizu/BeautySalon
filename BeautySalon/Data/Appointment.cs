using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int? ClientId { get; set; }

    public int? EmployeeId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public string? Status { get; set; }

    public decimal? TotalPrice { get; set; }

    public virtual ICollection<AppointmentsService> AppointmentsServices { get; set; } = new List<AppointmentsService>();

    public virtual Client? Client { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
