using Microsoft.AspNetCore.Mvc;
using SIPKAR.Models;
using SIPKAR.Models.Dto;
using SIPKAR.Services;

namespace SIPKAR.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Data users berhasil diambil",
                Data = users
            });
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "User tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "User berhasil ditemukan",
                Data = user
            });
        }

        // POST: api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserCreateDto dto)
        {
            var newUser = await _userService.RegisterAsync(dto);
            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Registrasi berhasil",
                Data = newUser
            });
        }

        // POST: api/users/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var user = await _userService.LoginAsync(dto);
            if (user == null)
            {
                return Unauthorized(new GeneralRespons
                {
                    StatusCode = "401",
                    Statusdesc = "Email atau password salah",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "Login berhasil",
                Data = user
            });
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserCreateDto dto)
        {
            var updatedUser = await _userService.UpdateUserAsync(id, dto);
            if (updatedUser == null)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "User tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "User berhasil diperbarui",
                Data = updatedUser
            });
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound(new GeneralRespons
                {
                    StatusCode = "404",
                    Statusdesc = "User tidak ditemukan",
                    Data = null
                });
            }

            return Ok(new GeneralRespons
            {
                StatusCode = "200",
                Statusdesc = "User berhasil dihapus",
                Data = null
            });
        }
    }
}
