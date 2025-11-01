using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class ServiceMaterial
{
    public int Id { get; set; }

    public int? ServiceId { get; set; }

    public int? MaterialId { get; set; }

    public int? QuantityPerService { get; set; }

    public virtual Material? Material { get; set; }

    public virtual Service? Service { get; set; }
}
