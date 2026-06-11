using Microsoft.EntityFrameworkCore;
using FinansTakip.Models;

namespace FinansTakip.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Islem> Islemler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Islem>()
                .HasOne(i => i.Kategori)
                .WithMany(k => k.Islemler)
                .HasForeignKey(i => i.KategoriId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Islem>()
                .HasOne(i => i.Kullanici)
                .WithMany(k => k.Islemler)
                .HasForeignKey(i => i.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
