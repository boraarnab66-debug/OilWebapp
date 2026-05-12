using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilDeptEvent
    {
        Task<List<OilwebOilDeptEventModel>> GetRecord(int? sphere, int? dcode);
        Task<int> AddRecord(OilwebOilDeptEventModel model);
        Task<OilwebOilDeptEventModel> UpdateRecord(OilwebOilDeptEventModel model);
    }
}