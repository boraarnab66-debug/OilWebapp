using System;
using System.Collections.Generic;

namespace OILWebApp.Models;

public partial class OilwebOilDepartmentDetail
{
    public int SphereCode { get; set; }

    public int Dcode { get; set; }

    public string? HodPhoto { get; set; }

    public string? HodMsg { get; set; }

    public string? Dname { get; set; }

    public int? DeptModuleid { get; set; }

    public string DeptModuleName { get; set; } = null!;

    public string? ModuleType { get; set; }

    public int DeptSubModid { get; set; }

    public string? DeptSubModuleText { get; set; }

    public string? DeptSubModuleContent { get; set; }

    public bool IsActive { get; set; }
}
