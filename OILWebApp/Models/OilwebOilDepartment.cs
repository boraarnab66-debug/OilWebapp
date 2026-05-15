using System;
using System.Collections.Generic;

namespace OILWebApp.Models;

public partial class OilwebOilDepartment
{
    public int SphereCode { get; set; }
    public int Dcode { get; set; }
    public string? Status { get; set; }       // was IsActive bool
    public string? Dname { get; set; }
    public string? DepyUrl { get; set; }      // note: depy_url not dept_url
    public int? Hits { get; set; }
}