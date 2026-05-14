#nullable disable
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IOilwebOilDepartmentDetail _det;
        private readonly IOilwebOilDeptEvent _event;
        private readonly IOilwebOilDeptModule _module;

        public HomeController(
            IOilwebOilDepartmentDetail det,
            IOilwebOilDeptEvent @event,
            IOilwebOilDeptModule module)
        {
            _det = det;
            _event = @event;
            _module = module;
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

        // Department Detail
        [HttpGet]
        public IActionResult CreateDepartmentDetail()
        {
            OilwebOilDepartmentDetailModel model = new OilwebOilDepartmentDetailModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartmentDetail(OilwebOilDepartmentDetailModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Handle photo upload ← NEW
            if (model.HodPhotoFile != null && model.HodPhotoFile.Length > 0)
            {
                var fileName = Path.GetFileName(model.HodPhotoFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.HodPhotoFile.CopyToAsync(stream);
                }
                model.HodPhoto = "/images/" + fileName;
            }

            int status = await _det.AddRecord(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ListDepartmentDetails()
        {
            var records = await _det.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDepartmentDetails(int? sphere, int? dcode, int? modid, int? submodid)
        {
            if (sphere == null || dcode == null || modid == null || submodid == null)
                return View(new OilwebOilDepartmentDetailModel());

            OilwebOilDepartmentDetailModel model = await _det.GetSubRecord(
                sphere.Value, dcode.Value, modid.Value, submodid.Value);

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
                return View(model);

            // Handle photo upload
            if (model.HodPhotoFile != null && model.HodPhotoFile.Length > 0)
            {
                // New photo uploaded — save it
                var fileName = Path.GetFileName(model.HodPhotoFile.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.HodPhotoFile.CopyToAsync(stream);
                }
                model.HodPhoto = "/images/" + fileName;
            }
            // If no new file uploaded, model.HodPhoto already has the
            // existing path from the hidden field — nothing to do

            var result = await _det.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("Index");
            ViewBag.Error = "Failed to update record!";
            return View(model);
        }

        // Dept Event
        [HttpGet]
        public IActionResult CreateDeptEvent()
        {
            OilwebOilDeptEventModel model = new OilwebOilDeptEventModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeptEvent(OilwebOilDeptEventModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            int status = await _event.AddRecord(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptEvents()
        {
            var records = await _event.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptEvent(int? sphere, int? dcode, string deptEventId)
        {
            if (sphere == null || dcode == null || deptEventId == null)
                return View(new OilwebOilDeptEventModel());

            OilwebOilDeptEventModel model = await _event.GetSubRecord(sphere, dcode, deptEventId);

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
                return View(model);
            }
            var result = await _event.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("Index");
            ViewBag.Error = "Failed to update record!";
            return View(model);
        }

        // Dept Module
        [HttpGet]
        public IActionResult CreateDeptModule()
        {
            OilwebOilDeptModuleModel model = new OilwebOilDeptModuleModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDeptModule(OilwebOilDeptModuleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            int status = await _module.AddRecord(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ListDeptModules()
        {
            var records = await _module.GetAllRecords();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> EditDeptModule(int? sphere, int? dcode, int? deptModuleid)
        {
            if (sphere == null || dcode == null || deptModuleid == null)
                return View(new OilwebOilDeptModuleModel());

            OilwebOilDeptModuleModel model = await _module.GetSubRecord(
                sphere.Value, dcode.Value, deptModuleid.Value);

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
                return View(model);
            }
            var result = await _module.UpdateRecord(model);
            if (result != null)
                return RedirectToAction("Index");
            ViewBag.Error = "Failed to update record!";
            return View(model);
        }
    }
}