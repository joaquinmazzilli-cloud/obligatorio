using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicaVidaSana.Pages.Login
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string UserName { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public IActionResult OnPost()
        {
           
            const string adminUser = "admin";
            const string adminPass = "1234";

            if (UserName == adminUser && Password == adminPass)
            {
                HttpContext.Session.SetString("AdminLogueado", "true");
                return RedirectToPage("/Index");
            }

            ErrorMessage = "Usuario o contraseña incorrectos.";
            return Page();
        }
    }
}
