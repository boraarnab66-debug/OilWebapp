#nullable disable
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Services
{
    public class OilwebOilDepartmentService : IOilwebOilDepartment
    {
        private readonly OilDbContext _context;

        public OilwebOilDepartmentService(OilDbContext context)
        {
            _context = context;
        }

        public async Task<List<OilwebOilDepartmentModel>> GetAllRecords()
        {
            return await _context.OilwebOilDepartments
                .Select(d => new OilwebOilDepartmentModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    Dname = d.Dname,
                    DepyUrl = d.DepyUrl,
                    Status = d.Status,
                    Hits = d.Hits
                }).ToListAsync();
        }

        public async Task<List<OilwebOilDepartmentModel>> GetBySphere(int sphereCode)
        {
            return await _context.OilwebOilDepartments
                .Where(d => d.SphereCode == sphereCode)
                .Select(d => new OilwebOilDepartmentModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    Dname = d.Dname,
                    DepyUrl = d.DepyUrl,
                    Status = d.Status,
                    Hits = d.Hits
                }).ToListAsync();
        }

        public async Task<OilwebOilDepartmentModel> GetSubRecord(int sphereCode, int dcode)
        {
            return await _context.OilwebOilDepartments
                .Where(d => d.SphereCode == sphereCode && d.Dcode == dcode)
                .Select(d => new OilwebOilDepartmentModel
                {
                    SphereCode = d.SphereCode,
                    Dcode = d.Dcode,
                    Dname = d.Dname,
                    DepyUrl = d.DepyUrl,
                    Status = d.Status,
                    Hits = d.Hits
                }).FirstOrDefaultAsync();
        }

        public async Task<int> GetNextDcodeForSphere(int sphereCode)
        {
            var baseCode = sphereCode * 10;
            var existing = await _context.OilwebOilDepartments
                .Where(d => d.SphereCode == sphereCode)
                .Select(d => d.Dcode)
                .ToListAsync();

            if (!existing.Any())
                return baseCode;

            return existing.Max() + 1;
        }

        public async Task<int> AddRecord(OilwebOilDepartmentModel model)
        {
            try
            {
                // Same dept name cannot exist in the same sphere
                var exists = await _context.OilwebOilDepartments
                    .AnyAsync(d =>
                        d.SphereCode == model.SphereCode &&
                        d.Dname.ToLower() == model.Dname.ToLower());

                if (exists) return -1; // duplicate

                var entity = new OilwebOilDepartment
                {
                    SphereCode = model.SphereCode,
                    Dcode = model.Dcode,
                    Dname = model.Dname,
                    DepyUrl = model.DepyUrl,
                    Status = model.Status ?? "Active",
                    Hits = 0
                };
                await _context.OilwebOilDepartments.AddAsync(entity);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception) { return 0; }
        }

        public async Task<OilwebOilDepartmentModel> UpdateRecord(OilwebOilDepartmentModel model)
        {
            try
            {
                var existing = await _context.OilwebOilDepartments
                    .FirstOrDefaultAsync(d =>
                        d.SphereCode == model.SphereCode &&
                        d.Dcode == model.Dcode);

                if (existing == null) return null;

                existing.Dname = model.Dname;
                existing.DepyUrl = model.DepyUrl;
                existing.Status = model.Status;

                await _context.SaveChangesAsync();
                return model;
            }
            catch (Exception) { return null; }
        }
    }
}