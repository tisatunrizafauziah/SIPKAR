using SIPKAR.Models.Db;
using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        Task<UserReadDto?> GetUserByIdAsync(int id);
        Task<UserReadDto> RegisterAsync(UserCreateDto dto);
        Task<UserReadDto?> UpdateUserAsync(int id, UserCreateDto dto);
        Task<bool> DeleteUserAsync(int id);
        Task<UserReadDto?> LoginAsync(UserLoginDto dto);
    }
}
