using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIPKAR.Models;
using SIPKAR.Models.Dto;
using SIPKAR.Services;
using System.Threading.Tasks;

namespace SIPKAR.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
  
    public class KaryawanController : ControllerBase
    {
        private readonly IKaryawanService _karyawanService;

        public KaryawanController(IKaryawanService karyawanService)
        {
            _karyawanService = karyawanService;
        }

        // GET: api/Karyawan
        [HttpGet(Name = "GetAllKaryawan")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _karyawanService.GetAllAsync();
            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Berhasil mengambil data karyawan",
                Data = data
            });
        }

        // GET: api/Karyawan/sorted
        [HttpGet("sorted", Name = "GetAllKaryawanSorted")]
        public async Task<IActionResult> GetAllSorted(
            [FromQuery] string sortBy = "NamaUser",
            [FromQuery] string sortOrder = "asc",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _karyawanService.GetAllBySort(sortBy, sortOrder, page, pageSize);
            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Berhasil mengambil data karyawan terurut",
                Data = result
            });
        }

        // GET: api/Karyawan/{id}
        [HttpGet("{id}", Name = "GetKaryawanById")]
        public async Task<IActionResult> GetById(int id)
        {
            var karyawan = await _karyawanService.GetByIdAsync(id);
            if (karyawan == null)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "Karyawan tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Berhasil mengambil data karyawan",
                Data = karyawan
            });
        }

        // POST: api/Karyawan
        [HttpPost(Name = "CreateKaryawan")]
        public async Task<IActionResult> Create([FromBody] KaryawanCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new GeneralRespons
                {
                    StatusCode = "400",
                    Statusdesc = "Validasi gagal",
                    Data = ModelState
                });
            }

            var created = await _karyawanService.CreateAsync(dto);
            return CreatedAtRoute("GetKaryawanById", new { id = created.Id }, new GeneralRespons
            {
                StatusCode = "201",
                Statusdesc = "Karyawan berhasil dibuat",
                Data = created
            });
        }

        // PUT: api/Karyawan/{id}
        [HttpPut("{id}", Name = "UpdateKaryawan")]
        public async Task<IActionResult> Update(int id, [FromBody] KaryawanUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new GeneralRespons
                {
                    StatusCode = "400",
                    Statusdesc = "Validasi gagal",
                    Data = ModelState
                });
            }

            var updated = await _karyawanService.UpdateAsync(id, dto);
            if (updated == null)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "Karyawan tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Karyawan berhasil diperbarui",
                Data = updated
            });
        }

        // DELETE: api/Karyawan/{id}
        [HttpDelete("{id}", Name = "DeleteKaryawan")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _karyawanService.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "Karyawan tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Karyawan berhasil dihapus",
                Data = null
            });
        }

        // GET: api/Karyawan/laporan/excel
        [HttpGet("laporan/excel", Name = "DownloadKaryawanExcel")]
        public async Task<IActionResult> DownloadExcel()
        {
            var file = await _karyawanService.GenerateExcelReportAsync();
            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "LaporanKaryawan.xlsx");
        }
    }
}
