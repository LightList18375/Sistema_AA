using Microsoft.EntityFrameworkCore;
using SistemaAA.model;
using SistemaAA.Model;

namespace MinhaApp.Model
{
    public class AppDbContext : DbContext
    {
        public DbSet<Sistema> Sistemas { get; set; }
        public DbSet<Operador> Operadores { get; set; }
        public DbSet<Radar> Radares { get; set; }
        public DbSet<Alvo> Alvos { get; set; }
        public DbSet<Artilharia> Artilharias { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=Sistema_AA;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
