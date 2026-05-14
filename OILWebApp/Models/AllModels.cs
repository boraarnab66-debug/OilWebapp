using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OILWebApp.Models
{
    public class OilwebOilDepartmentDetailModel
    {
        [Required(ErrorMessage = "Sphere Code is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Sphere Code must be greater than 0")]
        public int SphereCode { get; set; }

        [Required(ErrorMessage = "Dept Code is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Dept Code must be greater than 0")]
        public int Dcode { get; set; }

        // ← ADD THIS for file upload
        public IFormFile? HodPhotoFile { get; set; }

        [StringLength(100, ErrorMessage = "HOD Photo cannot exceed 100 characters")]
        public string? HodPhoto { get; set; }

        [StringLength(500, ErrorMessage = "HOD Message cannot exceed 500 characters")]
        public string? HodMsg { get; set; }

        [StringLength(100, ErrorMessage = "Dept Name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Dept Name can only contain letters, numbers and spaces")]
        public string? Dname { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Module ID must be greater than 0")]
        public int? DeptModuleid { get; set; }

        [Required(ErrorMessage = "Module Name is required")]
        [StringLength(100, ErrorMessage = "Module Name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Name can only contain letters, numbers and spaces")]
        public string DeptModuleName { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Module Type cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Type can only contain letters, numbers and spaces")]
        public string? ModuleType { get; set; }

        [Required(ErrorMessage = "Sub Module ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Sub Module ID must be greater than 0")]
        public int DeptSubModid { get; set; }

        [StringLength(100, ErrorMessage = "Sub Module Text cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Sub Module Text can only contain letters, numbers and spaces")]
        public string? DeptSubModuleText { get; set; }

        public string? DeptSubModuleContent { get; set; }
        public bool IsActive { get; set; }
    }

    public class OilwebOilDeptEventModel
    {
        [Required(ErrorMessage = "Event ID is required")]
        [StringLength(50, ErrorMessage = "Event ID cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Event ID can only contain letters and numbers")]
        public string DeptEventId { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Sphere Code must be greater than 0")]
        public int? SphereCode { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Dept Code must be greater than 0")]
        public int? Dcode { get; set; }

        [StringLength(500, ErrorMessage = "Event Text cannot exceed 500 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s.,!?-]+$", ErrorMessage = "Event Text contains invalid characters")]
        public string? EventText { get; set; }

        [Required(ErrorMessage = "Date Published is required")]
        [DataType(DataType.DateTime)]
        public DateTime DatePublished { get; set; }

        [StringLength(150, ErrorMessage = "Event URL cannot exceed 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9/._-]+$", ErrorMessage = "Event URL can only contain letters, numbers, and /._-")]
        public string? EventUrl { get; set; }
    }

    public class OilwebOilDeptModuleModel
    {
        [Required(ErrorMessage = "Dept Code is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Dept Code must be greater than 0")]
        public int Dcode { get; set; }

        [Required(ErrorMessage = "Sphere Code is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Sphere Code must be greater than 0")]
        public int SphereCode { get; set; }

        [Required(ErrorMessage = "Module ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Module ID must be greater than 0")]
        public int DeptModuleid { get; set; }

        [StringLength(100, ErrorMessage = "Module Name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Name can only contain letters, numbers and spaces")]
        public string? DeptModuleName { get; set; }

        [StringLength(100, ErrorMessage = "Module Type cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Type can only contain letters, numbers and spaces")]
        public string? ModuleType { get; set; }
    }
}