using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Service
{
    public int ServiceId { get; set; }

    public int? CategoryId { get; set; }

    public string ServiceName { get; set; } = null!;

    public int DurationMin { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<AppointmentsService> AppointmentsServices { get; set; } = new List<AppointmentsService>();

    public virtual ServiceCategory? Category { get; set; }

    public virtual ICollection<ServiceMaterial> ServiceMaterials { get; set; } = new List<ServiceMaterial>();
}
