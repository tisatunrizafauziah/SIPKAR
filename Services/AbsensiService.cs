using Microsoft.EntityFrameworkCore;
using SIPKAR.Models;
using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public class AbsensiService : IAbsensiService
    {
        private readonly AppDbContext _context;

        public AbsensiService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AbsensiDto>> GetAllAsync()
        {
            return await _context.Absensis
                .Include(a => a.Karyawan)
                .Select(a => new AbsensiDto
                {
                    Id = a.Id,
                    NamaKaryawan = a.Karyawan.User.Name,
                    Tanggal = a.Tanggal,
                    Status = a.Status.ToString()
                }).ToListAsync();
        }

        public async Task<AbsensiDto> GetByIdAsync(int id)
        {
            var absensi = await _context.Absensis
                .Include(a => a.Karyawan)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (absensi == null) return null;

            return new AbsensiDto
            {
                Id = absensi.Id,
                NamaKaryawan = absensi.Karyawan.User.Name,
                Tanggal = absensi.Tanggal,
                Status = absensi.Status.ToString()
            };
        }

        /*public async Task<AbsensiDto> CreateAsync(AbsensiCreateDto dto)
        {
            if (!Enum.TryParse(dto.Status, true, out AbsensiStatus statusEnum))
                throw new Exception("Status tidak valid");

            var absensi = new Absensi
            {
                KaryawanId = dto.KaryawanId,
                Tanggal = dto.Tanggal,
                Status = statusEnum
            };

            _context.Absensis.Add(absensi);
            await _context.SaveChangesAsync();

            var karyawan = await _context.Karyawans.FindAsync(dto.KaryawanId);

            return new AbsensiDto
            {
                Id = absensi.Id,
                NamaKaryawan = karyawan?.User.Name,
                Tanggal = absensi.Tanggal,
                Status = absensi.Status.ToString()
            };
        }
*/
        public async Task<AbsensiDto> CreateAsync(AbsensiCreateDto dto)
        {
            if (!Enum.TryParse(dto.Status, true, out AbsensiStatus statusEnum))
                throw new Exception("Status tidak valid");

            var absensi = new Absensi
            {
                KaryawanId = dto.KaryawanId,
                Tanggal = dto.Tanggal,
                Status = statusEnum
            };

            _context.Absensis.Add(absensi);
            await _context.SaveChangesAsync();

            // Muat User yang terkait
            var karyawan = await _context.Karyawans
                .Include(k => k.User)
                .FirstOrDefaultAsync(k => k.Id == dto.KaryawanId);

            return new AbsensiDto
            {
                Id = absensi.Id,
                NamaKaryawan = karyawan?.User?.Name,
                Tanggal = absensi.Tanggal,
                Status = absensi.Status.ToString()
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var absensi = await _context.Absensis.FindAsync(id);
            if (absensi == null) return false;

            _context.Absensis.Remove(absensi);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
