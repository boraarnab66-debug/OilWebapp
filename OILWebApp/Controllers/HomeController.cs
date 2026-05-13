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
            {
                return View(model);
            }
            int status = await _det.AddRecord(model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> ListDepartmentDetails(int? sphere, int? dcode)
        {
            if (sphere == null || dcode == null)
                return View(new List<OilwebOilDepartmentDetailModel>());

            var records = await _det.GetRecord(sphere.Value, dcode.Value);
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
            {
                return View(model);
            }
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
        public async Task<IActionResult> ListDeptEvents(int? sphere, int? dcode)
        {
            if (sphere == null || dcode == null)
                return View(new List<OilwebOilDeptEventModel>());

            var records = await _event.GetRecord(sphere, dcode);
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
        public async Task<IActionResult> ListDeptModules(int? sphere, int? dcode)
        {
            if (sphere == null || dcode == null)
                return View(new List<OilwebOilDeptModuleModel>());

            var records = await _module.GetRecord(sphere.Value, dcode.Value);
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