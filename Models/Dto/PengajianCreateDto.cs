namespace SIPKAR.Models.Dto
{
    public class PenggajianCreateDto
    {
        public int KaryawanId { get; set; }
        public string Bulan { get; set; }
        public decimal TotalGaji { get; set; }
        public decimal Potongan { get; set; }
        public DateTime TanggalPembayaran { get; set; }
    }
}
