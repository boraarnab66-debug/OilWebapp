using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OILWebApp.Models
{
    public class OilwebOilDepartmentDetailModel
    {
        [Required(ErrorMessage = "Sphere Name is required")]
        [Display(Name = "Sphere Name")]
        public int SphereCode { get; set; }

        [Display(Name = "Department Code")]
        public int Dcode { get; set; }

        public IFormFile? HodPhotoFile { get; set; }

        [StringLength(100)]
        [Display(Name = "HOD Photo")]
        public string? HodPhoto { get; set; }

        [StringLength(500)]
        [Display(Name = "Message from HOD")]
        public string? HodMsg { get; set; }

        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Department Name can only contain letters, numbers and spaces")]
        [Display(Name = "Department Name")]
        public string? Dname { get; set; }

        [Display(Name = "Module ID")]
        public int? DeptModuleid { get; set; }

        [Required(ErrorMessage = "Module Name is required")]
        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Name can only contain letters, numbers and spaces")]
        [Display(Name = "Module Name")]
        public string DeptModuleName { get; set; } = null!;

        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Type can only contain letters, numbers and spaces")]
        [Display(Name = "Module Type")]
        public string? ModuleType { get; set; }

        [Required(ErrorMessage = "Sub Module ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Sub Module ID must be greater than 0")]
        [Display(Name = "Sub Module ID")]
        public int DeptSubModid { get; set; }

        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Sub Module Text can only contain letters, numbers and spaces")]
        [Display(Name = "Sub Module Text")]
        public string? DeptSubModuleText { get; set; }

        [Display(Name = "Sub Module Content")]
        public string? DeptSubModuleContent { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
    }

    public class OilwebOilDeptEventModel
    {
        [Required(ErrorMessage = "Event ID is required")]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Event ID can only contain letters and numbers")]
        [Display(Name = "Event ID")]
        public string DeptEventId { get; set; } = null!;

        [Display(Name = "Sphere Name")]
        public int? SphereCode { get; set; }

        public string? SphereName { get; set; }

        [Display(Name = "Department Code")]
        public int? Dcode { get; set; }

        public string? Dname { get; set; }

        [StringLength(500)]
        [RegularExpression(@"^[a-zA-Z0-9\s.,!?-]+$", ErrorMessage = "Event Description contains invalid characters")]
        [Display(Name = "Event Description")]
        public string? EventText { get; set; }

        [Required(ErrorMessage = "Date Published is required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Date Published")]
        public DateTime DatePublished { get; set; }

        [StringLength(150)]
        [Display(Name = "Event URL")]
        public string? EventUrl { get; set; }
    }

    public class OilwebOilDeptModuleModel
    {
        [Required(ErrorMessage = "Department Code is required")]
        [Display(Name = "Department Code")]
        public int Dcode { get; set; }

        [Required(ErrorMessage = "Sphere Name is required")]
        [Display(Name = "Sphere Name")]
        public int SphereCode { get; set; }

        [Required(ErrorMessage = "Module ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Module ID must be greater than 0")]
        [Display(Name = "Module ID")]
        public int DeptModuleid { get; set; }

        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Name can only contain letters, numbers and spaces")]
        [Display(Name = "Module Name")]
        public string? DeptModuleName { get; set; }

        [StringLength(100)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Module Type can only contain letters, numbers and spaces")]
        [Display(Name = "Module Type")]
        public string? ModuleType { get; set; }
    }
}