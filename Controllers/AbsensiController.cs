using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIPKAR.Models.Dto;
using SIPKAR.Services;

namespace SIPKAR.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
  
    public class AbsensiController : ControllerBase
    {
        private readonly IAbsensiService _absensiService;

        public AbsensiController(IAbsensiService absensiService)
        {
            _absensiService = absensiService;
        }

        // GET: api/Absensi
        [HttpGet(Name = "GetAllAbsensi")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _absensiService.GetAllAsync();
            return Ok(result);
        }

        // GET: api/Absensi/{id}
        [HttpGet("{id}", Name = "GetAbsensiById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _absensiService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST: api/Absensi
        [HttpPost(Name = "CreateAbsensi")]
        public async Task<IActionResult> Create([FromBody] AbsensiCreateDto dto)
        {
            try
            {
                var result = await _absensiService.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/Absensi/{id}
        [HttpDelete("{id}", Name = "DeleteAbsensi")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _absensiService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
