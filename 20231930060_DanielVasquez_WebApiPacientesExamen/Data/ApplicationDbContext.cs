using Microsoft.EntityFrameworkCore;
using WebApiPacientesExamen.Entities;

namespace WebApiPacientesExamen.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
    }
}