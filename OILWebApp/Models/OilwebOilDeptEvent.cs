using System;
using System.Collections.Generic;

namespace OILWebApp.Models;

public partial class OilwebOilDeptEvent
{
    public string DeptEventId { get; set; } = null!;

    public int? SphereCode { get; set; }

    public int? Dcode { get; set; }

    public string? EventText { get; set; }

    public DateTime DatePublished { get; set; }

    public string? EventUrl { get; set; }
}
