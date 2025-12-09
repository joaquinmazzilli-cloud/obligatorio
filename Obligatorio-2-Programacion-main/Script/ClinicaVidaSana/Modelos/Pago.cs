using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVidaSana.Modelos
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        [Display(Name = "Consulta")]
        public int ConsultaMedicaId { get; set; }

        [ForeignKey(nameof(ConsultaMedicaId))]
        public ConsultaMedica ConsultaMedica { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de pago")]
        public DateTime FechaPago { get; set; }

        [Required]
        [Range(0, 1000000)]
        [DataType(DataType.Currency)]
        public decimal Monto { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Método de pago")]
     
        public string MetodoPago { get; set; } = null!;
    }
}
