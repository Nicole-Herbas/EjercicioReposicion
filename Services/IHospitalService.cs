using Security.Models;
using Security.Models.DTOS;

namespace Security.Services
{
    public interface IHospitalService
    {
        Task<IEnumerable<Hospital>> GetAll();
        Task<Hospital> GetOne(Guid id);
        Task<Hospital> CreateHospital(CreateHospitalDto dto);
        Task<IEnumerable<Hospital>> GetAllHospitals(int type);
        Task<Hospital?> UpdateHospital(Guid id, UpdateHospitalDto dto);
        Task<bool> DeleteHospital(Guid id);
    }
}
