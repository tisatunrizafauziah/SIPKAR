using SIPKAR.Models.Db;
using SIPKAR.Models.Dto;
using SIPKAR.Models;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

namespace SIPKAR.Services
{
    public class KaryawanService :  IKaryawanService
    {
        private readonly AppDbContext _context;

        public KaryawanService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<KaryawanDto>> GetAllAsync()
        {
            return await _context.Karyawans
                .Include(k => k.User) // jika ingin ambil nama user
                .Select(k => new KaryawanDto
                {
                    Id = k.Id,
                    UserId = k.UserId,
                    Jabatan = k.Jabatan,
                    GajiPokok = k.GajiPokok,
                    Tunjangan = k.Tunjangan,
                    NamaUser = k.User.Name// pastikan User punya properti Nama
                })
                .ToListAsync();
        }

        public async Task<PaginatedResult<KaryawanDto>> GetAllBySort(string sortBy, string sortOrder, int page, int pageSize)
        {
            var query = _context.Karyawans.Include(k => k.User).AsQueryable();

            // [ Sorting seperti sebelumnya ]

            int totalItems = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(k => new KaryawanDto
                {
                    Id = k.Id,
                    UserId = k.UserId,
                    Jabatan = k.Jabatan,
                    GajiPokok = k.GajiPokok,
                    Tunjangan = k.Tunjangan,
                    NamaUser = k.User.Name
                })
                .ToListAsync();

            return new PaginatedResult<KaryawanDto>
            {
                TotalItems = totalItems,
                CurrentPage = page,
                PageSize = pageSize,
                Items = items
            };
        }


        public async Task<KaryawanDto> GetByIdAsync(int id)
        {
            var karyawan = await _context.Karyawans
                .Include(k => k.User)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (karyawan == null) return null;

            return new KaryawanDto
            {
                Id = karyawan.Id,
                UserId = karyawan.UserId,
                Jabatan = karyawan.Jabatan,
                GajiPokok = karyawan.GajiPokok,
                Tunjangan = karyawan.Tunjangan,
                NamaUser = karyawan.User.Name
            };
        }

        public async Task<KaryawanDto> CreateAsync(KaryawanCreateDto dto)
        {
            var karyawan = new Karyawan
            {
                UserId = dto.UserId,
                Jabatan = dto.Jabatan,
                GajiPokok = dto.GajiPokok,
                Tunjangan = dto.Tunjangan
            };

            _context.Karyawans.Add(karyawan);
            await _context.SaveChangesAsync();

            return new KaryawanDto
            {
                Id = karyawan.Id,
                UserId = karyawan.UserId,
                Jabatan = karyawan.Jabatan,
                GajiPokok = karyawan.GajiPokok,
                Tunjangan = karyawan.Tunjangan
            };
        }

        public async Task<KaryawanDto> UpdateAsync(int id, KaryawanUpdateDto dto)
        {
            var karyawan = await _context.Karyawans.FindAsync(id);
            if (karyawan == null) return null;

            karyawan.Jabatan = dto.Jabatan;
            karyawan.GajiPokok = dto.GajiPokok;
            karyawan.Tunjangan = dto.Tunjangan;

            await _context.SaveChangesAsync();

            return new KaryawanDto
            {
                Id = karyawan.Id,
                UserId = karyawan.UserId,
                Jabatan = karyawan.Jabatan,
                GajiPokok = karyawan.GajiPokok,
                Tunjangan = karyawan.Tunjangan
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var karyawan = await _context.Karyawans.FindAsync(id);
            if (karyawan == null) return false;

            _context.Karyawans.Remove(karyawan);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<byte[]> GenerateExcelReportAsync()
        {
            var data = await _context.Karyawans
                .Include(k => k.User)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Data Karyawan");

            // Header
            worksheet.Cell(1, 1).Value = "No";
            worksheet.Cell(1, 2).Value = "Nama User";
            worksheet.Cell(1, 3).Value = "Jabatan";
            worksheet.Cell(1, 4).Value = "Gaji Pokok";
            worksheet.Cell(1, 5).Value = "Tunjangan";

            // Isi data
            for (int i = 0; i < data.Count; i++)
            {
                var k = data[i];
                worksheet.Cell(i + 2, 1).Value = i + 1;
                worksheet.Cell(i + 2, 2).Value = k.User.Name;
                worksheet.Cell(i + 2, 3).Value = k.Jabatan;
                worksheet.Cell(i + 2, 4).Value = k.GajiPokok;
                worksheet.Cell(i + 2, 5).Value = k.Tunjangan;
            }

            // Autofit kolom
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }

}
