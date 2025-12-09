using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaVidaSana.Modelos
{
    public class ConsultaMedica
    {
        [Key]
        public int IdConsulta { get; set; }

        [Required]
        [Display(Name = "Paciente")]
        public int PacienteId { get; set; }

        [ForeignKey(nameof(PacienteId))]
        public Paciente Paciente { get; set; } = null!;

        [Required]
        [Display(Name = "Médico")]
        public int MedicoId { get; set; }

        [ForeignKey(nameof(MedicoId))]
        public Medico Medico { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime FechaConsulta { get; set; }

        [Required]
        [DataType(DataType.Time)]
        [Display(Name = "Hora")]
        public TimeSpan HoraConsulta { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Estado")]
        // "Agendada", "Realizada", "Cancelada"
        public string EstadoConsulta { get; set; } = "Agendada";
    }
}
