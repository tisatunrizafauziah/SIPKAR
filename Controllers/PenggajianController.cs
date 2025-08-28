using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIPKAR.Models.Dto;
using SIPKAR.Services;

namespace SIPKAR.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
 
    public class PenggajianController : ControllerBase
    {
        private readonly IPenggajianService _service;

        public PenggajianController(IPenggajianService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PenggajianCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePenggajian(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
            {
                return NotFound(new { message = "Data penggajian tidak ditemukan." });
            }

            return Ok(new { message = "Data penggajian berhasil dihapus." });
        }

    }
}
