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
        private readonly IOilwebOilDepartment _dept;
        private readonly IOilwebOilSphere _sphere;

        public HomeController(
            IOilwebOilDepartmentDetail det,
            IOilwebOilDeptEvent @event,
            IOilwebOilDeptModule module,
            IOilwebOilDepartment dept,
            IOilwebOilSphere sphere)
        {
            _det = det;
            _event = @event;
            _module = module;
            _dept = dept;
            _sphere = sphere;
        }

        // ── Sphere Helpers ─────────────────────────────────────
        // Loads spheres from DB — drives all dropdowns across the app
        private async Task SetSphereViewBag()
        {
            var spheres = await _sphere.GetAllRecords();
            ViewBag.SphereList = spheres.Select(s => new SelectListItem
            {
                Value = s.SphereCode.ToString(),
                Text = $"{s.SphereCode} - {s.SphereName}"
            }).ToList();

            ViewBag.SphereMap = spheres.ToDictionary(
                s => s.SphereCode,
                s => (Name: s.SphereName ?? s.SphereCode.ToString(),
                      DCode: s.AddressCode ?? s.SphereCode * 10)
            );
        }

        // ── Event ID Generator ─────────────────────────────────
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

        // ── Home / Shared ──────────────────────────────────────

        public IActionResult Index() => View();
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });

        // ── Department Detail ──────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> CreateDepartmentDetail()
        {
            await SetSphereViewBag();
            return View(new OilwebOilDepartmentDetailModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartmentDetail(OilwebOilDepartmentDetailModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetSphereViewBag();
                return View(model);
            }

            // Dcode comes from department dropdown — no override needed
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
            await SetSphereViewBag();
            var records = await _det.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDepartmentDetails(int? sphere, int? dcode, int? modid, int? submodid)
        {
            await SetSphereViewBag();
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
                await SetSphereViewBag();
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
            await SetSphereViewBag();
            return View(model);
        }

        // ── Dept Event ─────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> CreateDeptEvent()
        {
            await SetSphereViewBag();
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
                await SetSphereViewBag();
                return View(model);
            }

            // Dcode comes directly from department dropdown — do NOT override it
            await _event.AddRecord(model);
            return RedirectToAction("ListDeptEvents");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptEvents()
        {
            await SetSphereViewBag();
            var records = await _event.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptEvent(int? sphere, int? dcode, string deptEventId)
        {
            await SetSphereViewBag();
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
                await SetSphereViewBag();
                return View(model);
            }

            var result = await _event.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDeptEvents");

            ViewBag.Error = "Failed to update record!";
            await SetSphereViewBag();
            return View(model);
        }

        // ── Dept Module ────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> CreateDeptModule()
        {
            await SetSphereViewBag();
            return View(new OilwebOilDeptModuleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeptModule(OilwebOilDeptModuleModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetSphereViewBag();
                return View(model);
            }

            // Dcode comes directly from department dropdown — do NOT override it
            await _module.AddRecord(model);
            return RedirectToAction("ListDeptModules");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptModules()
        {
            await SetSphereViewBag();
            var records = await _module.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptModule(int? sphere, int? dcode, int? deptModuleid)
        {
            await SetSphereViewBag();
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
                await SetSphereViewBag();
                return View(model);
            }

            var result = await _module.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDeptModules");

            ViewBag.Error = "Failed to update record!";
            await SetSphereViewBag();
            return View(model);
        }

        // ── Department ─────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> CreateDepartment()
        {
            await SetSphereViewBag();
            return View(new OilwebOilDepartmentModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartment(OilwebOilDepartmentModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetSphereViewBag();
                return View(model);
            }

            // Auto-generate next dcode for this sphere
            model.Dcode = await _dept.GetNextDcodeForSphere(model.SphereCode);

            var result = await _dept.AddRecord(model);

            if (result == 1)
                return RedirectToAction("ListDepartments");

            if (result == -1)
                ModelState.AddModelError("Dname",
                    "A department with this name already exists under this sphere!");
            else
                ViewBag.Error = "Failed to create department. Please try again.";

            await SetSphereViewBag();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ListDepartments()
        {
            await SetSphereViewBag();
            var records = await _dept.GetAllRecords();

            // Enrich with sphere names
            var spheres = await _sphere.GetAllRecords();
            var sphereNameMap = spheres.ToDictionary(s => s.SphereCode, s => s.SphereName);
            foreach (var r in records)
                r.SphereName = sphereNameMap.TryGetValue(r.SphereCode, out var name)
                    ? name : r.SphereCode.ToString();

            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDepartment(int? sphere, int? dcode)
        {
            await SetSphereViewBag();
            if (sphere == null || dcode == null)
                return View(new OilwebOilDepartmentModel());

            var model = await _dept.GetSubRecord(sphere.Value, dcode.Value);
            if (model == null)
            {
                ViewBag.Error = "Department not found!";
                return View(new OilwebOilDepartmentModel());
            }

            // Enrich with sphere name for display
            var sphereRec = await _sphere.GetRecord(sphere.Value);
            model.SphereName = sphereRec?.SphereName ?? sphere.ToString();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartment(OilwebOilDepartmentModel model)
        {
            if (!ModelState.IsValid)
            {
                await SetSphereViewBag();
                return View(model);
            }

            var result = await _dept.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListDepartments");

            ViewBag.Error = "Failed to update department!";
            await SetSphereViewBag();
            return View(model);
        }

        // ── Sphere ─────────────────────────────────────────────

        [HttpGet]
        public IActionResult CreateSphere()
        {
            return View(new OilwebOilSphereModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSphere(OilwebOilSphereModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _sphere.AddRecord(model);

            if (result == 1)
                return RedirectToAction("ListSpheres");

            if (result == -1)
                ModelState.AddModelError("SphereName", "A sphere with this name already exists!"); 
            else
                ViewBag.Error = "Failed to create sphere. Please try again.";

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ListSpheres()
        {
            var records = await _sphere.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditSphere(int? sphereCode)
        {
            if (sphereCode == null)
                return View(new OilwebOilSphereModel());

            var model = await _sphere.GetRecord(sphereCode.Value);
            if (model == null)
            {
                ViewBag.Error = "Sphere not found!";
                return View(new OilwebOilSphereModel());
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSphere(OilwebOilSphereModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _sphere.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("ListSpheres");

            ViewBag.Error = "Failed to update sphere!";
            return View(model);
        }

        // ── AJAX Endpoints ─────────────────────────────────────

        // Get departments for a sphere — used by dropdowns in Create forms
        [HttpGet]
        public async Task<IActionResult> GetDepartmentsBySphere(int sphereCode)
        {
            var depts = await _dept.GetBySphere(sphereCode);
            return Json(depts.Select(d => new { d.Dcode, d.Dname }));
        }

        // Get next available sphere code — used by CreateSphere page on load
        [HttpGet]
        public async Task<IActionResult> GetNextSphereCode()
        {
            var spheres = await _sphere.GetAllRecords();
            int next = spheres.Any() ? spheres.Max(s => s.SphereCode) + 1 : 1;
            return Json(next);
        }
    }
}
