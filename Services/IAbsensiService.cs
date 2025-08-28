using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public interface IAbsensiService
    {
        Task<List<AbsensiDto>> GetAllAsync();
        Task<AbsensiDto> GetByIdAsync(int id);
        Task<AbsensiDto> CreateAsync(AbsensiCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

