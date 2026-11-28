using Microsoft.EntityFrameworkCore;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Personel> Personeller => Set<Personel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Personel>(entity =>
            {
                entity.Property(p => p.Ad).HasMaxLength(50).IsRequired();
                entity.Property(p => p.Soyad).HasMaxLength(50).IsRequired();
                entity.Property(p => p.Email).HasMaxLength(100).IsRequired();
                entity.Property(p => p.Departman).HasMaxLength(60).IsRequired();
                entity.Property(p => p.Pozisyon).HasMaxLength(60).IsRequired();
                entity.HasIndex(p => p.Email).IsUnique();
            });
        }
    }
}
