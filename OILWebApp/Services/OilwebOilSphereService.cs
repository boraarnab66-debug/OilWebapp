#nullable disable
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Services
{
    public class OilwebOilSphereService : IOilwebOilSphere
    {
        private readonly OilDbContext _context;

        public OilwebOilSphereService(OilDbContext context)
        {
            _context = context;
        }

        public async Task<List<OilwebOilSphereModel>> GetAllRecords()
        {
            return await _context.OilwebOilSpheres
                .OrderBy(s => s.SphereCode)
                .Select(s => new OilwebOilSphereModel
                {
                    SphereCode = s.SphereCode,
                    SphereName = s.SphereName,
                    AddressCode = s.AddressCode,
                    ImageUrl = s.ImageUrl,
                    SphereLink = s.SphereLink
                }).ToListAsync();
        }

        public async Task<OilwebOilSphereModel> GetRecord(int sphereCode)
        {
            return await _context.OilwebOilSpheres
                .Where(s => s.SphereCode == sphereCode)
                .Select(s => new OilwebOilSphereModel
                {
                    SphereCode = s.SphereCode,
                    SphereName = s.SphereName,
                    AddressCode = s.AddressCode,
                    ImageUrl = s.ImageUrl,
                    SphereLink = s.SphereLink
                }).FirstOrDefaultAsync();
        }

        public async Task<int> AddRecord(OilwebOilSphereModel model)
        {
            try
            {
                // Check duplicate sphere name (case-insensitive)
                var exists = await _context.OilwebOilSpheres
                    .AnyAsync(s => s.SphereName.ToLower() == model.SphereName.ToLower());
                if (exists) return -1;

                var entity = new OilwebOilSphere
                {
                    SphereCode = model.SphereCode,
                    SphereName = model.SphereName,
                    AddressCode = model.AddressCode,
                    ImageUrl = model.ImageUrl,
                    SphereLink = model.SphereLink
                };
                await _context.OilwebOilSpheres.AddAsync(entity);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<OilwebOilSphereModel> UpdateRecord(OilwebOilSphereModel model)
        {
            try
            {
                var existing = await _context.OilwebOilSpheres
                    .FirstOrDefaultAsync(s => s.SphereCode == model.SphereCode);

                if (existing == null) return null;

                existing.SphereName = model.SphereName;
                existing.AddressCode = model.AddressCode;
                existing.ImageUrl = model.ImageUrl;
                existing.SphereLink = model.SphereLink;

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