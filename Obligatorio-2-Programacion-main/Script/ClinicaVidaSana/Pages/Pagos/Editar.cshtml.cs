using ClinicaVidaSana.Datos;
using ClinicaVidaSana.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Pages.Pagos
{
    public class EditarModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditarModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pago Pago { get; set; } = null!;

        // Dentro de ClinicaVidaSana.Pages.Pagos.EditarModel

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Si hay errores de validación, recargar las listas si existieran (aunque no las tienes aquí)
                return Page();
            }

            // 1. Cargar el objeto original de la Base de Datos
            var pagoDB = await _context.Pagos.FindAsync(Pago.IdPago);

            if (pagoDB == null)
            {
                return NotFound();
            }

            // 2. Aplicar manualmente solo las propiedades que pueden ser modificadas
            //    (Evita modificar ConsultaMedicaId si no se carga en el formulario)
            pagoDB.FechaPago = Pago.FechaPago;
            pagoDB.Monto = Pago.Monto;
            pagoDB.MetodoPago = Pago.MetodoPago;

            // Si la consulta asociada (ConsultaMedicaId) puede ser modificada en el formulario:
            // pagoDB.ConsultaMedicaId = Pago.ConsultaMedicaId; 

            try
            {
                // 3. Guardar solo los cambios rastreados en pagoDB
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Manejo de errores de concurrencia si fuera necesario
                // ...
                return Page();
            }

            return RedirectToPage("Index");
        }
    }
}