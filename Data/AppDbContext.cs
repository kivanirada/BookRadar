using BookRadar.Models;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<HistorialBusqueda> HistorialBusquedas => Set<HistorialBusqueda>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistorialBusqueda>(e =>
            {
                e.ToTable("HistorialBusquedas");
                e.Property(p => p.Autor).HasMaxLength(200).IsRequired();
                e.Property(p => p.Titulo).HasMaxLength(500).IsRequired();
                e.Property(p => p.Editorial).HasMaxLength(300);
                e.Property(p => p.FechaConsulta).IsRequired();
                e.HasIndex(p => new { p.Autor, p.FechaConsulta });
            });
        }
    }
}
