using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilDepartmentDetail
    {
        Task<List<OilwebOilDepartmentDetailModel>> GetRecord(int sphere, int dcode);
        Task<int> AddRecord(OilwebOilDepartmentDetailModel model);
        Task<OilwebOilDepartmentDetailModel> UpdateRecord(OilwebOilDepartmentDetailModel model);
        Task<OilwebOilDepartmentDetailModel> GetSubRecord(int sphere, int dcode, int modid, int submodid);
        Task<List<OilwebOilDepartmentDetailModel>> GetAllRecords();
    }
}