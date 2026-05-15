using OILWebApp.Models;

namespace OILWebApp.Services.Interfaces
{
    public interface IOilwebOilSphere
    {
        Task<List<OilwebOilSphereModel>> GetAllRecords();
        Task<OilwebOilSphereModel> GetRecord(int sphereCode);
        Task<int> AddRecord(OilwebOilSphereModel model);
        Task<OilwebOilSphereModel> UpdateRecord(OilwebOilSphereModel model);
    }
}