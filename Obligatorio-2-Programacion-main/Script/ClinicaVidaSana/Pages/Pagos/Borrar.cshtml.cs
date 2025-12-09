using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Pagos
{
    public class BorrarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BorrarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pago Pago { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Pago = await _context.Pagos
                .Include(p => p.ConsultaMedica)
                    .ThenInclude(c => c.Paciente)
                .Include(p => p.ConsultaMedica)
                    .ThenInclude(c => c.Medico)
                .FirstOrDefaultAsync(p => p.IdPago == id);

            if (Pago == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var pago = await _context.Pagos.FindAsync(Pago.IdPago);

            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}

