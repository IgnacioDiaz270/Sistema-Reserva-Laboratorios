using Microsoft.EntityFrameworkCore;
using Prueba3_ReservaLaboratorios_Base.Models; 

namespace Prueba3_ReservaLaboratorios_Base.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ReservaLaboratorio> Reservas { get; set; }
    }
}