using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilDeptModule
    {
        Task<List<OilwebOilDeptModuleModel>> GetRecord(int sphere, int dcode);
        Task<OilwebOilDeptModuleModel> GetSubRecord(int sphere, int dcode, int deptModuleid);
        Task<int> AddRecord(OilwebOilDeptModuleModel model);
        Task<OilwebOilDeptModuleModel> UpdateRecord(OilwebOilDeptModuleModel model);
        Task<List<OilwebOilDeptModuleModel>> GetAllRecords();
    }
}
