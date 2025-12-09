using ClinicaVidaSana.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Paciente> Pacientes => Set<Paciente>();
        public DbSet<Medico> Medicos => Set<Medico>();
        public DbSet<Administrativo> Administrativos => Set<Administrativo>();
        public DbSet<ConsultaMedica> ConsultasMedicas => Set<ConsultaMedica>();
        public DbSet<Pago> Pagos => Set<Pago>();
    }
}

