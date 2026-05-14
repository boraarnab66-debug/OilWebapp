#nullable disable
using Microsoft.EntityFrameworkCore;
using OILWebApp.Models;
using OILWebApp.Services.Interfaces;

namespace OILWebApp.Services
{
    public class OilwebOilDeptEventService : IOilwebOilDeptEvent
    {
        private readonly OilDbContext _context;
        public OilwebOilDeptEventService(OilDbContext context)
        {
            _context = context;
        }

        // Get All Records ← NEW
        public async Task<List<OilwebOilDeptEventModel>> GetAllRecords()
        {
            return await _context.OilwebOilDeptEvents
                .Select(e => new OilwebOilDeptEventModel
                {
                    DeptEventId = e.DeptEventId,
                    SphereCode = e.SphereCode,
                    Dcode = e.Dcode,
                    EventText = e.EventText,
                    DatePublished = e.DatePublished,
                    EventUrl = e.EventUrl,

                }).ToListAsync();
        }

        // Get Records
        public async Task<List<OilwebOilDeptEventModel>> GetRecord(int? sphere, int? dcode)
        {
            return await _context.OilwebOilDeptEvents
                .Where(e => e.SphereCode == sphere && e.Dcode == dcode)
                .Select(e => new OilwebOilDeptEventModel
                {
                    DeptEventId = e.DeptEventId,
                    SphereCode = e.SphereCode,
                    Dcode = e.Dcode,
                    EventText = e.EventText,
                    DatePublished = e.DatePublished,
                    EventUrl = e.EventUrl
                }).ToListAsync();
        }

        // Get Sub Record
        public async Task<OilwebOilDeptEventModel> GetSubRecord(int? sphere, int? dcode, string deptEventId)
        {
            return await _context.OilwebOilDeptEvents
                .Where(e =>
                    e.SphereCode == sphere &&
                    e.Dcode == dcode &&
                    e.DeptEventId == deptEventId)
                .Select(e => new OilwebOilDeptEventModel
                {
                    DeptEventId = e.DeptEventId,
                    SphereCode = e.SphereCode,
                    Dcode = e.Dcode,
                    EventText = e.EventText,
                    DatePublished = e.DatePublished,
                    EventUrl = e.EventUrl
                }).FirstOrDefaultAsync();
        }

        // Add Record
        public async Task<int> AddRecord(OilwebOilDeptEventModel model)
        {
            try
            {
                var entity = new OilwebOilDeptEvent
                {
                    DeptEventId = model.DeptEventId,
                    SphereCode = model.SphereCode,
                    Dcode = model.Dcode,
                    EventText = model.EventText,
                    DatePublished = model.DatePublished,
                    EventUrl = model.EventUrl
                };
                await _context.OilwebOilDeptEvents.AddAsync(entity);
                await _context.SaveChangesAsync();
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        // Update Record
        public async Task<OilwebOilDeptEventModel> UpdateRecord(OilwebOilDeptEventModel model)
        {
            try
            {
                var existing = await _context.OilwebOilDeptEvents
                    .FirstOrDefaultAsync(e => e.DeptEventId == model.DeptEventId);
                if (existing == null) return null;
                // DatePublished is part of primary key - DO NOT update it
                existing.SphereCode = model.SphereCode;
                existing.Dcode = model.Dcode;
                existing.EventText = model.EventText;
                existing.EventUrl = model.EventUrl;
                await _context.SaveChangesAsync();
                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateRecord Error: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                return null;
            }
        }
    }
}