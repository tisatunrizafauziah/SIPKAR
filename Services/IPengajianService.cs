using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public interface IPenggajianService
    {
        Task<List<PenggajianDto>> GetAllAsync();
        Task<PenggajianDto> GetByIdAsync(int id);
        Task<PenggajianDto> CreateAsync(PenggajianCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
