using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilDeptEvent
    {
        Task<List<OilwebOilDeptEventModel>> GetRecord(int? sphere, int? dcode);
        Task<OilwebOilDeptEventModel> GetSubRecord(int? sphere, int? dcode, string deptEventId);
        Task<int> AddRecord(OilwebOilDeptEventModel model);
        Task<OilwebOilDeptEventModel> UpdateRecord(OilwebOilDeptEventModel model);
        Task<List<OilwebOilDeptEventModel>> GetAllRecords();
    }
}