using Microsoft.EntityFrameworkCore;
using SIPKAR.Models.Db;

namespace SIPKAR.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { 
        
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Karyawan> Karyawans { get; set; }
        public DbSet<Absensi> Absensis { get; set; }
        public DbSet<Penggajian> Penggajians { get; set; }


    }
}
