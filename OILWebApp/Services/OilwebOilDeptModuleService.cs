#nullable disable
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Services
{
    public class OilwebOilDeptModuleService : IOilwebOilDeptModule
    {
        private readonly OilDbContext _context;
        public OilwebOilDeptModuleService(OilDbContext context)
        {
            _context = context;
        }

        // Get All Records ← NEW
        public async Task<List<OilwebOilDeptModuleModel>> GetAllRecords()
        {
            return await _context.OilwebOilDeptModules
                .Select(m => new OilwebOilDeptModuleModel
                {
                    Dcode = m.Dcode,
                    SphereCode = m.SphereCode,
                    DeptModuleid = m.DeptModuleid,
                    DeptModuleName = m.DeptModuleName,
                    ModuleType = m.ModuleType
                }).ToListAsync();
        }

        // Get Records
        public async Task<List<OilwebOilDeptModuleModel>> GetRecord(int sphere, int dcode)
        {
            return await _context.OilwebOilDeptModules
                .Where(m => m.SphereCode == sphere && m.Dcode == dcode)
                .Select(m => new OilwebOilDeptModuleModel
                {
                    Dcode = m.Dcode,
                    SphereCode = m.SphereCode,
                    DeptModuleid = m.DeptModuleid,
                    DeptModuleName = m.DeptModuleName,
                    ModuleType = m.ModuleType
                }).ToListAsync();
        }

        // Get Sub Record
        public async Task<OilwebOilDeptModuleModel> GetSubRecord(int sphere, int dcode, int deptModuleid)
        {
            return await _context.OilwebOilDeptModules
                .Where(m =>
                    m.SphereCode == sphere &&
                    m.Dcode == dcode &&
                    m.DeptModuleid == deptModuleid)
                .Select(m => new OilwebOilDeptModuleModel
                {
                    Dcode = m.Dcode,
                    SphereCode = m.SphereCode,
                    DeptModuleid = m.DeptModuleid,
                    DeptModuleName = m.DeptModuleName,
                    ModuleType = m.ModuleType
                }).FirstOrDefaultAsync();
        }

        // Add Record
        public async Task<int> AddRecord(OilwebOilDeptModuleModel model)
        {
            try
            {
                var entity = new OilwebOilDeptModule
                {
                    Dcode = model.Dcode,
                    SphereCode = model.SphereCode,
                    DeptModuleid = model.DeptModuleid,
                    DeptModuleName = model.DeptModuleName,
                    ModuleType = model.ModuleType
                };
                await _context.OilwebOilDeptModules.AddAsync(entity);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        // Update Record
        public async Task<OilwebOilDeptModuleModel> UpdateRecord(OilwebOilDeptModuleModel model)
        {
            try
            {
                var existing = await _context.OilwebOilDeptModules
                    .FirstOrDefaultAsync(m =>
                        m.Dcode == model.Dcode &&
                        m.SphereCode == model.SphereCode &&
                        m.DeptModuleid == model.DeptModuleid);
                if (existing == null) return null;
                existing.DeptModuleName = model.DeptModuleName;
                existing.ModuleType = model.ModuleType;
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