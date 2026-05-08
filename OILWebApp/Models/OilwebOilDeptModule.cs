using System;
using System.Collections.Generic;

namespace OILWebApp.Models;

public partial class OilwebOilDeptModule
{
    public int Dcode { get; set; }

    public int SphereCode { get; set; }

    public int DeptModuleid { get; set; }

    public string? DeptModuleName { get; set; }

    public string? ModuleType { get; set; }
}
