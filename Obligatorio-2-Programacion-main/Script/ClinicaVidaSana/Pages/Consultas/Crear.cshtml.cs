using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Consultas
{
    public class CrearModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly TurnosService _turnosService;

        public CrearModel(ApplicationDbContext context, TurnosService turnosService)
        {
            _context = context;
            _turnosService = turnosService;
        }

        [BindProperty]
        public ConsultaMedica Consulta { get; set; } = new ConsultaMedica();

        public SelectList PacientesSelect { get; set; } = null!;
        public SelectList MedicosSelect { get; set; } = null!;

        public async Task OnGetAsync()
        {
            PacientesSelect = new SelectList(await _context.Pacientes.ToListAsync(), "Id", "Apellido");
            MedicosSelect = new SelectList(await _context.Medicos.ToListAsync(), "Id", "Apellido");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            var (ok, error) = await _turnosService.ValidarYCrearConsultaAsync(Consulta);

            if (!ok)
            {
                ModelState.AddModelError(string.Empty, error ?? "No se pudo agendar la consulta.");
                await OnGetAsync();
                return Page();
            }

            return RedirectToPage("Index");
        }
    }
}