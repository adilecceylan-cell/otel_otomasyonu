using System.Data.Entity;

namespace OtelOtomasyon
{
    internal class MusterilerDbContext : DbContext
    {
        public DbSet<Musteriler> Musteriler { get; set; }
        public DbSet<Oda> Odalar { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Rezervasyon> Rezervasyonlar { get; set; }
    }
}