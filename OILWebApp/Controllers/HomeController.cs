#nullable disable
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Controllers
{
    public class HomeController : Controller
    {
        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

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

        // Dept Module
        [HttpGet]
        public IActionResult CreateDeptModule()
        {
            return View();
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
    }
}