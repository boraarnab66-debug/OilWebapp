#nullable disable
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IOilwebOilDepartmentDetail _det;
        private readonly IOilwebOilDeptEvent _event;
        private readonly IOilwebOilDeptModule _module;

        // Sphere mapping: SphereCode → (Name, DeptCode)
        private static readonly Dictionary<int, (string Name, int DCode)> _sphereMap = new()
        {
            { 1, ("1", 10) },
            { 2, ("2", 20) },
            { 3, ("3", 30) },
            { 4, ("4", 40) },
            { 5, ("5", 50) },
            { 6, ("6", 60) },
            { 7, ("7", 70) },
            { 8, ("8", 80) },
            { 9, ("9", 90) },
            { 10, ("10", 100) },
        };

        public HomeController(
            IOilwebOilDepartmentDetail det,
            IOilwebOilDeptEvent @event,
            IOilwebOilDeptModule module)
        {
            _det = det;
            _event = @event;
            _module = module;
        }

        // Helper: pass sphere dropdown to view
        private void SetSphereViewBag()
        {
            ViewBag.SphereList = _sphereMap.Select(s => new SelectListItem
            {
                Value = s.Key.ToString(),
                Text = s.Value.Name
            }).ToList();

            ViewBag.SphereMap = _sphereMap;
        }

        // Helper: get sphere name from code
        private string GetSphereName(int? code)
        {
            if (code == null) return "-";
            return _sphereMap.TryGetValue(code.Value, out var val) ? val.Name : code.ToString();
        }

        // Helper: auto-generate next Event ID
        private async Task<string> GenerateNextEventId()
        {
            var allEvents = await _event.GetAllRecords();
            if (allEvents == null || !allEvents.Any())
                return "EVT001";

            var lastNum = allEvents
                .Where(e => e.DeptEventId != null && e.DeptEventId.StartsWith("EVT"))
                .Select(e => {
                    int.TryParse(e.DeptEventId.Substring(3), out int n);
                    return n;
                })
                .DefaultIfEmpty(0)
                .Max();

            return $"EVT{(lastNum + 1):D3}";
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        // ── Department Detail ──────────────────────────────────

        [HttpGet]
        public IActionResult CreateDepartmentDetail()
        {
            SetSphereViewBag();
            return View(new OilwebOilDepartmentDetailModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartmentDetail(OilwebOilDepartmentDetailModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            // Auto-set Dcode from sphere map
            if (_sphereMap.TryGetValue(model.SphereCode, out var sphere))
                model.Dcode = sphere.DCode;

            // Handle photo upload
            if (model.HodPhotoFile != null && model.HodPhotoFile.Length > 0)
            {
                var fileName = Path.GetFileName(model.HodPhotoFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.HodPhotoFile.CopyToAsync(stream);
                model.HodPhoto = "/images/" + fileName;
            }

            await _det.AddRecord(model);
            return RedirectToAction("ListDepartmentDetails");
        }

        [HttpGet]
        public async Task<IActionResult> ListDepartmentDetails()
        {
            ViewBag.SphereMap = _sphereMap;
            var records = await _det.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDepartmentDetails(int? sphere, int? dcode, int? modid, int? submodid)
        {
            SetSphereViewBag();
            if (sphere == null || dcode == null || modid == null || submodid == null)
                return View(new OilwebOilDepartmentDetailModel());

            var model = await _det.GetSubRecord(sphere.Value, dcode.Value, modid.Value, submodid.Value);
            if (model == null)
            {
                ViewBag.Error = "Record not found!";
                return View(new OilwebOilDepartmentDetailModel());
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartmentDetails(OilwebOilDepartmentDetailModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            if (model.HodPhotoFile != null && model.HodPhotoFile.Length > 0)
            {
                var fileName = Path.GetFileName(model.HodPhotoFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await model.HodPhotoFile.CopyToAsync(stream);
                model.HodPhoto = "/images/" + fileName;
            }

            var result = await _det.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDepartmentDetails");

            ViewBag.Error = "Failed to update record!";
            SetSphereViewBag();
            return View(model);
        }

        // ── Dept Event ──────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> CreateDeptEvent()
        {
            SetSphereViewBag();
            var model = new OilwebOilDeptEventModel
            {
                DeptEventId = await GenerateNextEventId(),
                DatePublished = DateTime.Now
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeptEvent(OilwebOilDeptEventModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            // Auto-set Dcode from sphere
            if (model.SphereCode.HasValue && _sphereMap.TryGetValue(model.SphereCode.Value, out var s))
                model.Dcode = s.DCode;

            await _event.AddRecord(model);
            return RedirectToAction("ListDeptEvents");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptEvents()
        {
            ViewBag.SphereMap = _sphereMap;
            var records = await _event.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptEvent(int? sphere, int? dcode, string deptEventId)
        {
            SetSphereViewBag();
            if (sphere == null || dcode == null || deptEventId == null)
                return View(new OilwebOilDeptEventModel());

            var model = await _event.GetSubRecord(sphere, dcode, deptEventId);
            if (model == null)
            {
                ViewBag.Error = "Record not found!";
                return View(new OilwebOilDeptEventModel());
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDeptEvent(OilwebOilDeptEventModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            var result = await _event.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDeptEvents");

            ViewBag.Error = "Failed to update record!";
            SetSphereViewBag();
            return View(model);
        }

        // ── Dept Module ─────────────────────────────────────────

        [HttpGet]
        public IActionResult CreateDeptModule()
        {
            SetSphereViewBag();
            return View(new OilwebOilDeptModuleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeptModule(OilwebOilDeptModuleModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            // Auto-set Dcode from sphere
            if (_sphereMap.TryGetValue(model.SphereCode, out var sm))
                model.Dcode = sm.DCode;

            await _module.AddRecord(model);
            return RedirectToAction("ListDeptModules");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptModules()
        {
            ViewBag.SphereMap = _sphereMap;
            var records = await _module.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptModule(int? sphere, int? dcode, int? deptModuleid)
        {
            SetSphereViewBag();
            if (sphere == null || dcode == null || deptModuleid == null)
                return View(new OilwebOilDeptModuleModel());

            var model = await _module.GetSubRecord(sphere.Value, dcode.Value, deptModuleid.Value);
            if (model == null)
            {
                ViewBag.Error = "Record not found!";
                return View(new OilwebOilDeptModuleModel());
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDeptModule(OilwebOilDeptModuleModel model)
        {
            if (!ModelState.IsValid)
            {
                SetSphereViewBag();
                return View(model);
            }

            var result = await _module.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDeptModules");

            ViewBag.Error = "Failed to update record!";
            SetSphereViewBag();
            return View(model);
        }
    }
}