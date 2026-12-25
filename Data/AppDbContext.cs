using BLM4581DersNotlari.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BLM4581DersNotlari.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ders> Dersler { get; set; } = default!;
        public DbSet<Not> Notlar { get; set; } = default!;
        public DbSet<Yorum> Yorumlar { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ders>().HasData(
                new Ders { Id = 1, DersKodu = "BLM4581", DersAdi = "Ağ Tabanlı Teknolojiler ve Uygulamaları" },
                new Ders { Id = 2, DersKodu = "BLM3032", DersAdi = "Bilgisayar Ağları" },
                new Ders { Id = 3, DersKodu = "BLM3067", DersAdi = "Algoritmalar" }
            );
        }
    }
}