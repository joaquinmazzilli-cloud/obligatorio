using System.ComponentModel.DataAnnotations;

namespace ClinicaVidaSana.Modelos
{
    public class Medico : Persona
    {
        [Required, StringLength(100)]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; } = null!; 

        [Required, StringLength(50)]
        [Display(Name = "Matrícula")]
        public string Matricula { get; set; } = null!;

        [Required, StringLength(100)]
        [Display(Name = "Usuario (email)")]
        public string NombreUsuario { get; set; } = null!;

        [Required, StringLength(100)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = null!;

        [Required, StringLength(100)]
        [Display(Name = "Días de atención")]
        public string DiasAtencion { get; set; } = null!;

        [Required, StringLength(100)]
        [Display(Name = "Horarios disponibles")]
        public string HorariosDisponibles { get; set; } = null!;
    }
}
