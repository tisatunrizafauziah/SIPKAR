using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public interface IKaryawanService
    {
        Task<IEnumerable<KaryawanDto>> GetAllAsync();
        Task<PaginatedResult<KaryawanDto>> GetAllBySort(string sortBy, string sortOrder, int page, int pageSize);

        Task<KaryawanDto> GetByIdAsync(int id);
        Task<KaryawanDto> CreateAsync(KaryawanCreateDto dto);
        Task<KaryawanDto> UpdateAsync(int id, KaryawanUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<byte[]> GenerateExcelReportAsync();

    }

}
