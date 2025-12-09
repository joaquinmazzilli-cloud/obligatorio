using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicaVidaSana.Pages.Medicos
{
    public class BorrarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BorrarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Medico? Medico { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Medico = await _context.Medicos.FindAsync(id);

            if (Medico == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var medico = await _context.Medicos.FindAsync(Medico.Id);

            if (medico != null)
            {
                _context.Medicos.Remove(medico);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }
    }
}
