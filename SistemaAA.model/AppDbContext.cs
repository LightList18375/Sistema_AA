using Microsoft.EntityFrameworkCore;
using SistemaAA.model;

namespace SistemaAA.model
{
    public class AppDbContext : DbContext
    {
        public DbSet<Sistema> Sistema { get; set; }
        public DbSet<Operador> Operador { get; set; }
        public DbSet<Radar> Radar { get; set; }
        public DbSet<Alvo> Alvos { get; set; }
        public DbSet<Artilharia> Artilharia { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=Sistema_AA;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===================== SISTEMA =====================
            modelBuilder.Entity<Sistema>(entity =>
            {
                entity.ToTable("Sistema");
                entity.HasKey(s => s.Id_sistema);

                // Relacionamentos reversos
                entity.HasMany(s => s.Radares)
                      .WithOne(r => r.Sistema)
                      .HasForeignKey(r => r.Id_sistema);

                entity.HasMany(s => s.Operadores)
                      .WithOne(o => o.Sistema)
                      .HasForeignKey(o => o.Id_sistema);

                entity.HasMany(s => s.Alvos)
                      .WithOne(a => a.Sistema)
                      .HasForeignKey(a => a.Id_sistema);

                entity.HasMany(s => s.Artilharias)
                      .WithOne(a => a.Sistema)
                      .HasForeignKey(a => a.Id_sistema);
            });

            // ===================== RADAR =====================
            modelBuilder.Entity<Radar>(entity =>
            {
                entity.ToTable("Radar");
                entity.HasKey(r => r.Id_radar);

                entity.Property(r => r.Id_radar).HasColumnName("Id_radar");
                entity.Property(r => r.Id_sistema).HasColumnName("Id_sistema");

                entity.HasOne(r => r.Sistema)
                      .WithMany(s => s.Radares)
                      .HasForeignKey(r => r.Id_sistema)
                      .HasConstraintName("FK_Radar_Sistema");
            });

            // ===================== OPERADOR =====================
            modelBuilder.Entity<Operador>(entity =>
            {
                entity.ToTable("Operador");
                entity.HasKey(o => o.Id_operador);

                entity.Property(o => o.Id_operador).HasColumnName("Id_operador");
                entity.Property(o => o.Id_sistema).HasColumnName("Id_sistema");

                entity.HasOne(o => o.Sistema)
                      .WithMany(s => s.Operadores)
                      .HasForeignKey(o => o.Id_sistema)
                      .HasConstraintName("FK_Operador_Sistema");
            });

            // ===================== ALVO =====================
            modelBuilder.Entity<Alvo>(entity =>
            {
                entity.ToTable("Alvos");
                entity.HasKey(a => a.Id_alvos);

                entity.Property(a => a.Id_alvos).HasColumnName("Id_alvos");
                entity.Property(a => a.Id_sistema).HasColumnName("Id_sistema");

                entity.HasOne(a => a.Sistema)
                      .WithMany(s => s.Alvos)
                      .HasForeignKey(a => a.Id_sistema)
                      .HasConstraintName("FK_Alvos_Sistema");
            });

            // ===================== ARTILHARIA =====================
            modelBuilder.Entity<Artilharia>(entity =>
            {
                entity.ToTable("Artilharia");
                entity.HasKey(a => a.Id_arma);

                entity.Property(a => a.Id_arma).HasColumnName("Id_arma");
                entity.Property(a => a.Id_sistema).HasColumnName("Id_sistema");

                entity.HasOne(a => a.Sistema)
                      .WithMany(s => s.Artilharias)
                      .HasForeignKey(a => a.Id_sistema)
                      .HasConstraintName("FK_Artilharia_Sistema");
            });
        }
    }
}
