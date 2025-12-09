using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicaVidaSana.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
            // **VERIFICACIÓN DE SESIÓN (PROTECCIÓN)**
            if (HttpContext.Session.GetString("AdminLogueado") != "true")
            {
                // Si no hay sesión, lo redirige al login
                return RedirectToPage("/Login");
            }

            return Page(); // Si la sesión existe, muestra la página
        }
    }
}