using System.ComponentModel.DataAnnotations;

namespace SIPKAR.Models.Dto
{
    public class KaryawanCreateDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public string Jabatan { get; set; }

        [Range(0, double.MaxValue)]
        public decimal GajiPokok { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Tunjangan { get; set; }
    }
}
