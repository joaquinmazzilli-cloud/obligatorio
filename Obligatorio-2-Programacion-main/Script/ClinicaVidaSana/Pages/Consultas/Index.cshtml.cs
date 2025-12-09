using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Consultas
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ConsultaMedica> Consultas { get; set; } = new List<ConsultaMedica>();

        public async Task OnGetAsync()
        {
            Consultas = await _context.ConsultasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .OrderBy(c => c.FechaConsulta)
                .ThenBy(c => c.HoraConsulta)
                .ToListAsync();
        }
    }
}
