namespace OILWebApp.Models
{
    public class OilwebOilDepartmentDetailModel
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

    public class OilwebOilDeptEventModel
    {
        public string DeptEventId { get; set; } = null!;

        public int? SphereCode { get; set; }

        public int? Dcode { get; set; }

        public string? EventText { get; set; }

        public DateTime DatePublished { get; set; }

        public string? EventUrl { get; set; }
    }

    public class OilwebOilDeptModuleModel
    {
        public int Dcode { get; set; }

        public int SphereCode { get; set; }

        public int DeptModuleid { get; set; }

        public string? DeptModuleName { get; set; }

        public string? ModuleType { get; set; }
    }
}
