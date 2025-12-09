using System.ComponentModel.DataAnnotations;

namespace ClinicaVidaSana.Modelos
{
    public class Paciente : Persona
    {
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [StringLength(100)]
        [Display(Name = "Obra social")]
        public string? ObraSocial { get; set; }

        [Required]
        [Display(Name = "Nombre de usuario (email)")]
        public string NombreUsuario { get; set; } = null!;

        [Required, StringLength(100)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = null!;
    }
}
