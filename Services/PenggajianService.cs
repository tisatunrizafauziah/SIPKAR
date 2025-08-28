using Microsoft.EntityFrameworkCore;
using SIPKAR.Models;
using SIPKAR.Models.Db;
using SIPKAR.Models.Dto;

namespace SIPKAR.Services
{
    public class PenggajianService : IPenggajianService
    {
        private readonly AppDbContext _context;

        public PenggajianService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<PenggajianDto>> GetAllAsync()
        {
            return await _context.Penggajians
                .Include(p => p.Karyawan)
                    .ThenInclude(k => k.User)
                .Select(p => new PenggajianDto
                {
                    Id = p.Id,
                    NamaKaryawan = p.Karyawan.User.Name,
                    Bulan = p.Bulan,
                    TotalGaji = p.TotalGaji,
                    Potongan = p.Potongan,
                    TanggalPembayaran = p.TanggalPembayaran
                }).ToListAsync();
        }

        public async Task<PenggajianDto> GetByIdAsync(int id)
        {
            var data = await _context.Penggajians
                .Include(p => p.Karyawan)
                    .ThenInclude(k => k.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (data == null) return null;

            return new PenggajianDto
            {
                Id = data.Id,
                NamaKaryawan = data.Karyawan.User.Name,
                Bulan = data.Bulan,
                TotalGaji = data.TotalGaji,
                Potongan = data.Potongan,
                TanggalPembayaran = data.TanggalPembayaran
            };
        }

        public async Task<PenggajianDto> CreateAsync(PenggajianCreateDto dto)
        {
            var penggajian = new Penggajian
            {
                KaryawanId = dto.KaryawanId,
                Bulan = dto.Bulan,
                TotalGaji = dto.TotalGaji,
                Potongan = dto.Potongan,
                TanggalPembayaran = dto.TanggalPembayaran
            };

            _context.Penggajians.Add(penggajian);
            await _context.SaveChangesAsync();

            var karyawan = await _context.Karyawans
                .Include(k => k.User)
                .FirstOrDefaultAsync(k => k.Id == penggajian.KaryawanId);

            return new PenggajianDto
            {
                Id = penggajian.Id,
                NamaKaryawan = karyawan?.User?.Name,
                Bulan = penggajian.Bulan,
                TotalGaji = penggajian.TotalGaji,
                Potongan = penggajian.Potongan,
                TanggalPembayaran = penggajian.TanggalPembayaran
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var penggajian = await _context.Penggajians.FindAsync(id);
            if (penggajian == null) return false;

            _context.Penggajians.Remove(penggajian);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
