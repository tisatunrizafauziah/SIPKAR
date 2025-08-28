using SIPKAR.Models.Db;

namespace SIPKAR.Models.Db
{
    public class Karyawan
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Jabatan { get; set; }
        public decimal GajiPokok { get; set; }
        public decimal Tunjangan { get; set; }

        // Optional: Navigational property jika Anda menggunakan ORM seperti Entity Framework
        public User User { get; set; }
    }
}

