using System.ComponentModel.DataAnnotations;

namespace ClinicaVidaSana.Modelos
{
    public class Administrativo : Persona 
    {
        [Required, StringLength(100)]
        [Display(Name = "Usuario (email)")]
        public string NombreUsuario { get; set; } = null!;

        [Required, StringLength(100)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = null!;
    }
}
