using System.ComponentModel.DataAnnotations;

namespace ClinicaVidaSana.Modelos
{
    public class Persona
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = null!;

        [Required, StringLength(50)]
        public string Apellido { get; set; } = null!;

        [Required, StringLength(20)]
        [Display(Name = "Documento")]
        public string NumeroDocumento { get; set; } = null!;
    }
}
