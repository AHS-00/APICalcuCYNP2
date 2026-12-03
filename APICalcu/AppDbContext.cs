using APICalcu.Modelos;
using Microsoft.EntityFrameworkCore;

namespace APICalcu
{
    /// <summary>
    /// Contexto de Entity Framework que conecta el API con la base de datos Calculadora.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones) { }

        /// <summary>Representa la tabla HistorialConversiones.</summary>
        public DbSet<HistorialConversion> HistorialConversiones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistorialConversion>().ToTable("HistorialConversiones");
            modelBuilder.Entity<HistorialConversion>().HasKey(historial => historial.Id);
        }
    }
}
