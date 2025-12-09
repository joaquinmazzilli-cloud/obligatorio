using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Pagos
{
    public class CrearModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CrearModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pago Pago { get; set; } = new Pago();

        public List<SelectListItem> ConsultasSelect { get; set; } = new();

        public async Task OnGetAsync()
        {
            await CargarConsultasAsync();
        }

        private async Task CargarConsultasAsync()
        {
            var consultas = await _context.ConsultasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .OrderByDescending(c => c.FechaConsulta)
                .ThenByDescending(c => c.HoraConsulta)
                .ToListAsync();

            ConsultasSelect = consultas.Select(c => new SelectListItem
            {
                Value = c.IdConsulta.ToString(),
                Text = $"{c.FechaConsulta:dd/MM/yyyy} {c.HoraConsulta} - {c.Paciente.Apellido} {c.Paciente.Nombre} con {c.Medico.Apellido} ({c.Medico.Especialidad})"
            }).ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarConsultasAsync();
                return Page();
            }

            _context.Pagos.Add(Pago);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
