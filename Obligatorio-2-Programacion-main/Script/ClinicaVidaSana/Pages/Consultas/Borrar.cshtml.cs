using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Consultas
{
    public class BorrarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BorrarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ConsultaMedica? Consulta { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Consulta = await _context.ConsultasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(c => c.IdConsulta == id);

            if (Consulta == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var consulta = await _context.ConsultasMedicas.FindAsync(Consulta.IdConsulta);

            if (consulta != null)
            {
                _context.ConsultasMedicas.Remove(consulta);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
