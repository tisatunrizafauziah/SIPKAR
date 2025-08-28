namespace SIPKAR.Models.Dto
{
    public class AbsensiCreateDto
    {
        public int KaryawanId { get; set; }
        public DateTime Tanggal { get; set; }
        public string Status { get; set; } // pakai string agar mudah dari request body
    }
}
