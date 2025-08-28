namespace SIPKAR.Models.Dto
{
    public class PenggajianDto
    {
        public int Id { get; set; }
        public string NamaKaryawan { get; set; }
        public string Bulan { get; set; }
        public decimal TotalGaji { get; set; }
        public decimal Potongan { get; set; }
        public DateTime TanggalPembayaran { get; set; }
    }
}
