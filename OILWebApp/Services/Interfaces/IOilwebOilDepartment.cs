using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilDepartment
    {
        Task<List<OilwebOilDepartmentModel>> GetAllRecords();
        Task<List<OilwebOilDepartmentModel>> GetBySphere(int sphereCode);
        Task<OilwebOilDepartmentModel> GetSubRecord(int sphereCode, int dcode);
        Task<int> AddRecord(OilwebOilDepartmentModel model);
        Task<OilwebOilDepartmentModel> UpdateRecord(OilwebOilDepartmentModel model);
        Task<int> GetNextDcodeForSphere(int sphereCode);
    }
}