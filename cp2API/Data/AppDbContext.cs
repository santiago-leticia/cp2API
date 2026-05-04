using Microsoft.EntityFrameworkCore;
using cp2API.Models;

namespace cp2API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }

        public DbSet<Carro> Carros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Carro>().ToTable("Carros");
            modelBuilder.Entity<Carro>().Property(g => g.Id).HasColumnName("Id");
            modelBuilder.Entity<Carro>().Property(g => g.Modelo).HasColumnName("Modelo");
            modelBuilder.Entity<Carro>().Property(g => g.Marca).HasColumnName("Marca");
            modelBuilder.Entity<Carro>().Property(g => g.Ano).HasColumnName("Ano");
            modelBuilder.Entity<Carro>().Property(g => g.Valor_Diaria).HasColumnName("Valor_Diaria");

            base.OnModelCreating(modelBuilder);
        }
    }
}
