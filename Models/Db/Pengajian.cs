using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIPKAR.Models.Db
{
    [Table("penggajian")]
    public class Penggajian
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Karyawan")]
        public int KaryawanId { get; set; }

        public string Bulan { get; set; }

        public decimal TotalGaji { get; set; }

        public decimal Potongan { get; set; }

        public DateTime TanggalPembayaran { get; set; }

        public Karyawan Karyawan { get; set; }
    }
}
