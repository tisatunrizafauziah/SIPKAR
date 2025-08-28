using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SIPKAR.Models.Db
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        [Column(TypeName = "enum('admin', 'karyawan')")]
        public string Role { get; set; } = "karyawan";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
