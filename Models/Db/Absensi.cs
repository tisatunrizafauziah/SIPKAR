using SIPKAR.Models.Db;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SIPKAR.Models
{
    [Table("absensi")]
    public class Absensi
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Karyawan")]
        public int KaryawanId { get; set; }

        public DateTime Tanggal { get; set; }

        [Required]
        [EnumDataType(typeof(AbsensiStatus))]
        public AbsensiStatus Status { get; set; }

        public Karyawan Karyawan { get; set; }
    }

    public enum AbsensiStatus
    {
        hadir,
        izin,
        sakit,
        alpha
    }
}