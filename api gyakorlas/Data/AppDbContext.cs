using System.Collections.Generic;
using System.Reflection.Emit;
using FogadoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace api_gyakorlas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Szoba> Szobak { get; set; } = null!;
        public DbSet<Vendeg> Vendegek { get; set; } = null!;
        public DbSet<Foglalas> Foglalasok { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Szoba>(entity =>
            {
                entity.ToTable("szobak");
                entity.HasKey(e => e.szazon);
                entity.Property(e => e.szazon).HasColumnName("szazon");
                entity.Property(e => e.sznev).HasColumnName("sznev").IsRequired();
                entity.Property(e => e.agy).HasColumnName("agy");
                entity.Property(e => e.potagy).HasColumnName("potagy");
            });

            modelBuilder.Entity<Vendeg>(entity =>
            {
                entity.ToTable("vendegek");
                entity.HasKey(e => e.vsorsz);
                entity.Property(e => e.vsorsz).HasColumnName("vsorsz");
                entity.Property(e => e.vnev).HasColumnName("vnev").IsRequired();
                entity.Property(e => e.irsz).HasColumnName("irsz");
            });

            modelBuilder.Entity<Foglalas>(entity =>
            {
                entity.ToTable("foglalasok");
                entity.HasKey(e => e.fsorsz);
                entity.Property(e => e.fsorsz).HasColumnName("fsorsz");
                entity.Property(e => e.vendeg).HasColumnName("vendeg");
                entity.Property(e => e.szoba).HasColumnName("szoba");
                entity.Property(e => e.erk).HasColumnName("erk");
                entity.Property(e => e.tav).HasColumnName("tav");
                entity.Property(e => e.fo).HasColumnName("fo");

                entity.HasOne(f => f.Vendeg)
                      .WithMany(v => v.Foglalasok)
                      .HasForeignKey(f => f.vendeg)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Szoba)
                      .WithMany(s => s.Foglalasok)
                      .HasForeignKey(f => f.szoba)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
