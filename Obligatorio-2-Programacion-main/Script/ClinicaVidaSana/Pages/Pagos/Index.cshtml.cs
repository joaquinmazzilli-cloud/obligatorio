using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Pagos
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Pago> Pagos { get; set; } = new List<Pago>();

        public async Task OnGetAsync()
        {
            Pagos = await _context.Pagos
                .Include(p => p.ConsultaMedica)
                    .ThenInclude(c => c.Paciente)
                .Include(p => p.ConsultaMedica)
                    .ThenInclude(c => c.Medico)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();
        }
    }
}
