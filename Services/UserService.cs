using Microsoft.EntityFrameworkCore;
using SIPKAR.Models;
using SIPKAR.Models.Db;
using SIPKAR.Models.Dto;
using System.Security.Cryptography;
using System.Text;

namespace SIPKAR.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        // 🔑 Hash password
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private UserReadDto ToReadDto(User user) => new UserReadDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .Select(u => ToReadDto(u))
                .ToListAsync();
        }

        public async Task<UserReadDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            return user == null ? null : ToReadDto(user);
        }

        public async Task<UserReadDto> RegisterAsync(UserCreateDto dto)
        {
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                Role = "karyawan"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return ToReadDto(user);
        }

        public async Task<UserReadDto?> UpdateUserAsync(int id, UserCreateDto dto)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null)
                return null;

            existingUser.Name = dto.Name;
            existingUser.Email = dto.Email;
            existingUser.PasswordHash = HashPassword(dto.Password);

            await _context.SaveChangesAsync();
            return ToReadDto(existingUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<UserReadDto?> LoginAsync(UserLoginDto dto)
        {
            var hash = HashPassword(dto.Password);
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.PasswordHash == hash);

            return user == null ? null : ToReadDto(user);
        }
    }
}
