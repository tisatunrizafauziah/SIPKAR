namespace SIPKAR.Models.Dto
{
    public class KaryawanDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Jabatan { get; set; }
        public decimal GajiPokok { get; set; }
        public decimal Tunjangan { get; set; }

        // Optional: Menyediakan properti tambahan jika ingin menampilkan data user
        public string? NamaUser { get; set; }
    }

}
