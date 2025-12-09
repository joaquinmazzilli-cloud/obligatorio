using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Medicos
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Medico> Medicos { get; set; } = new List<Medico>();

        public async Task OnGetAsync()
        {
            Medicos = await _context.Medicos
                .OrderBy(m => m.Especialidad)
                .ThenBy(m => m.Apellido)
                .ThenBy(m => m.Nombre)
                .ToListAsync();
        }
    }
}
