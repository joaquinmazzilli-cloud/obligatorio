using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Consultas
{
    public class EditarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ConsultaMedica? Consulta { get; set; } = null!;

        public SelectList PacientesSelect { get; set; } = null!;
        public SelectList MedicosSelect { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Consulta = await _context.ConsultasMedicas
                .Include(c => c.Paciente)
                .Include(c => c.Medico)
                .FirstOrDefaultAsync(c => c.IdConsulta == id);

            if (Consulta == null)
                return NotFound();

            await CargarCombosAsync();
            return Page();
        }

        private async Task CargarCombosAsync()
        {
            var pacientes = await _context.Pacientes
                .OrderBy(p => p.Apellido)
                .ThenBy(p => p.Nombre)
                .ToListAsync();

            var medicos = await _context.Medicos
                .OrderBy(m => m.Especialidad)
                .ThenBy(m => m.Apellido)
                .ToListAsync();

            PacientesSelect = new SelectList(pacientes, "Id", "NombreCompleto", Consulta?.PacienteId);
            MedicosSelect = new SelectList(medicos, "Id", "NombreCompleto", Consulta?.MedicoId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync();
                return Page();
            }

            var consultaBD = await _context.ConsultasMedicas.FindAsync(Consulta.IdConsulta);

            if (consultaBD == null)
                return NotFound();

            consultaBD.PacienteId = Consulta.PacienteId;
            consultaBD.MedicoId = Consulta.MedicoId;
            consultaBD.FechaConsulta = Consulta.FechaConsulta;
            consultaBD.HoraConsulta = Consulta.HoraConsulta;
            consultaBD.EstadoConsulta = Consulta.EstadoConsulta;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}