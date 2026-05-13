#nullable disable
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;
using System.Threading.Tasks;

namespace OILWebApp.Services
{
    public class OilwebOilDepartmentDetailService : IOilwebOilDepartmentDetail
    {
        private readonly OilDbContext _context;

        public OilwebOilDepartmentDetailService(OilDbContext context)
        {
            _context = context;
        }

        // Get All Records ← NEW
        public async Task<List<OilwebOilDepartmentDetailModel>> GetAllRecords()
        {
            return await _context.OilwebOilDepartmentDetails
                .Select(d => new OilwebOilDepartmentDetailModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    HodPhoto = d.HodPhoto,
                    HodMsg = d.HodMsg,
                    Dname = d.Dname,
                    DeptModuleid = d.DeptModuleid,
                    DeptModuleName = d.DeptModuleName,
                    ModuleType = d.ModuleType,
                    DeptSubModid = d.DeptSubModid,
                    DeptSubModuleText = d.DeptSubModuleText,
                    DeptSubModuleContent = d.DeptSubModuleContent,
                    IsActive = d.IsActive
                }).ToListAsync();
        }

        // Get Records
        public async Task<List<OilwebOilDepartmentDetailModel>> GetRecord(int sphere, int dcode)
        {
            return await _context.OilwebOilDepartmentDetails
                .Where(d => d.SphereCode == sphere && d.Dcode == dcode)
                .Select(d => new OilwebOilDepartmentDetailModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    HodPhoto = d.HodPhoto,
                    HodMsg = d.HodMsg,
                    Dname = d.Dname,
                    DeptModuleid = d.DeptModuleid,
                    DeptModuleName = d.DeptModuleName,
                    ModuleType = d.ModuleType,
                    DeptSubModid = d.DeptSubModid,
                    DeptSubModuleText = d.DeptSubModuleText,
                    DeptSubModuleContent = d.DeptSubModuleContent,
                    IsActive = d.IsActive
                }).ToListAsync();
        }

        // Get Sub Record
        public async Task<OilwebOilDepartmentDetailModel> GetSubRecord(int sphere, int dcode, int modid, int submodid)
        {
            return await _context.OilwebOilDepartmentDetails
                .Where(d => d.SphereCode == sphere && d.Dcode == dcode && d.DeptModuleid == modid && d.DeptSubModid == submodid)
                .Select(d => new OilwebOilDepartmentDetailModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    HodPhoto = d.HodPhoto,
                    HodMsg = d.HodMsg,
                    Dname = d.Dname,
                    DeptModuleid = d.DeptModuleid,
                    DeptModuleName = d.DeptModuleName,
                    ModuleType = d.ModuleType,
                    DeptSubModid = d.DeptSubModid,
                    DeptSubModuleText = d.DeptSubModuleText,
                    DeptSubModuleContent = d.DeptSubModuleContent,
                    IsActive = d.IsActive
                }).FirstOrDefaultAsync();
        }

        // Add Record
        public async Task<int> AddRecord(OilwebOilDepartmentDetailModel model)
        {
            try
            {
                var entity = new OilwebOilDepartmentDetail
                {
                    SphereCode = model.SphereCode,
                    Dcode = model.Dcode,
                    HodPhoto = model.HodPhoto,
                    HodMsg = model.HodMsg,
                    Dname = model.Dname,
                    DeptModuleid = model.DeptModuleid,
                    DeptModuleName = model.DeptModuleName,
                    ModuleType = model.ModuleType,
                    DeptSubModid = model.DeptSubModid,
                    DeptSubModuleText = model.DeptSubModuleText,
                    DeptSubModuleContent = model.DeptSubModuleContent,
                    IsActive = model.IsActive
                };
                await _context.OilwebOilDepartmentDetails.AddAsync(entity);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        // Update Record
        public async Task<OilwebOilDepartmentDetailModel> UpdateRecord(OilwebOilDepartmentDetailModel model)
        {
            try
            {
                var existing = await _context.OilwebOilDepartmentDetails
                    .FirstOrDefaultAsync(d =>
                        d.SphereCode == model.SphereCode &&
                        d.Dcode == model.Dcode &&
                        d.DeptModuleName == model.DeptModuleName &&
                        d.DeptSubModid == model.DeptSubModid);

                if (existing == null) return null;

                existing.HodPhoto = model.HodPhoto;
                existing.HodMsg = model.HodMsg;
                existing.Dname = model.Dname;
                existing.DeptModuleid = model.DeptModuleid;
                existing.ModuleType = model.ModuleType;
                existing.DeptSubModuleText = model.DeptSubModuleText;
                existing.DeptSubModuleContent = model.DeptSubModuleContent;
                existing.IsActive = model.IsActive;

                await _context.SaveChangesAsync();
                return model;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}