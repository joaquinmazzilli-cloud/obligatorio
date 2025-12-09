using ClinicaVidaSana.Datos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Reportes
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ConsultasPorEspecialidadVm> ConsultasPorEspecialidad { get; set; } = new List<ConsultasPorEspecialidadVm>();
        public IList<MedicosMasConsultadosVm> MedicosMasConsultados { get; set; } = new List<MedicosMasConsultadosVm>();

        public class ConsultasPorEspecialidadVm
        {
            public string Especialidad { get; set; } = null!;
            public int CantidadConsultas { get; set; }
        }

        public class MedicosMasConsultadosVm
        {
            public string NombreMedico { get; set; } = null!;
            public string Especialidad { get; set; } = null!;
            public int CantidadConsultas { get; set; }
        }

        public async Task OnGetAsync()
        {
            ConsultasPorEspecialidad = await _context.ConsultasMedicas
                .Include(c => c.Medico)
                .GroupBy(c => c.Medico.Especialidad)
                .Select(g => new ConsultasPorEspecialidadVm
                {
                    Especialidad = g.Key,
                    CantidadConsultas = g.Count()
                })
                .OrderByDescending(x => x.CantidadConsultas)
                .ToListAsync();

            MedicosMasConsultados = await _context.ConsultasMedicas
                .Include(c => c.Medico)
                .GroupBy(c => new { c.Medico.Id, c.Medico.Apellido, c.Medico.Nombre, c.Medico.Especialidad })
                .Select(g => new MedicosMasConsultadosVm
                {
                    NombreMedico = g.Key.Apellido + " " + g.Key.Nombre,
                    Especialidad = g.Key.Especialidad,
                    CantidadConsultas = g.Count()
                })
                .OrderByDescending(x => x.CantidadConsultas)
                .ToListAsync();
        }
    }
}

