using System;
using System.Collections.Generic;

namespace BeautySalon.Data;

public partial class Material
{
    public int MaterialId { get; set; }

    public string MaterialName { get; set; } = null!;

    public int? Quantity { get; set; }

    public string? Unit { get; set; }

    public virtual ICollection<ServiceMaterial> ServiceMaterials { get; set; } = new List<ServiceMaterial>();
}
