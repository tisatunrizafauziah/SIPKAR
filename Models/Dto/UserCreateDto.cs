using System.ComponentModel.DataAnnotations;

namespace SIPKAR.Models.Dto
{
    public class UserCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }  // akan di-hash di backend

        public string Role { get; set; } = "karyawan";
    }
}
