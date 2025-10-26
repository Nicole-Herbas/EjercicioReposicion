using Microsoft.EntityFrameworkCore;
using Security.Models;
using Security.Models.DTOS;
using Security.Repositories;

namespace Security.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _repo;
        public HospitalService(IHospitalRepository repo)
        {
            _repo = repo;
        }
        public async Task<Hospital> CreateHospital(CreateHospitalDto dto)
        {
            var hospital = new Hospital
            {
                Id = dto.Id,
                Name = dto.Name,
                Address = dto.Address,
                Type = dto.Type
            };
            await _repo.Add(hospital);
            return hospital;
        }

        public async Task<bool> DeleteHospital(Guid id)
        {
            var existing = await _repo.GetOne(id);
            if (existing == null) return false;
            await _repo.Delete(id);
            return true;
        }

        public async Task<IEnumerable<Hospital>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<IEnumerable<Hospital>> GetAllHospitals(int type)
        {
            return await _repo.GetAllHospitals(type);
        }

        public async Task<Hospital> GetOne(Guid id)
        {
            return await _repo.GetOne(id);
        }

        public async Task<Hospital?> UpdateHospital(Guid id, UpdateHospitalDto dto)
        {
            var existing = await _repo.GetOne(id);
            if (existing is null) return null;

            existing.Name = dto.Name?.Trim() ?? existing.Name;
            existing.Address = dto.Address?.Trim() ?? existing.Address;
            existing.Type = dto.Type ?? existing.Type;
            await _repo.Update(existing);
            return existing;
        }
    }
}
