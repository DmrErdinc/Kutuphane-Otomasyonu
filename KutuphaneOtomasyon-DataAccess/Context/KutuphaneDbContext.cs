using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KutuphaneOtomasyon_Entity.Entities;

namespace KutuphaneOtomasyon_DataAccess.Context
{
    public class KutuphaneDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public KutuphaneDbContext(DbContextOptions<KutuphaneDbContext> options) : base(options)
        {
        }

        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<KitapKopya> KitapKopyalari { get; set; }
        public DbSet<Uye> Uyeler { get; set; }
        public DbSet<Odunc> Oduncler { get; set; }
        public DbSet<GecikmeCeza> GecikmeCezalari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kitap>()
                .HasIndex(k => k.Isbn)
                .IsUnique();

            modelBuilder.Entity<Uye>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Uye>()
                .Property(u => u.ToplamCeza)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<GecikmeCeza>()
                .HasOne(g => g.Uye)
                .WithMany(u => u.Cezalar)
                .HasForeignKey(g => g.UyeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GecikmeCeza>()
                .HasOne(g => g.Odunc)
                .WithMany()
                .HasForeignKey(g => g.OduncId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
