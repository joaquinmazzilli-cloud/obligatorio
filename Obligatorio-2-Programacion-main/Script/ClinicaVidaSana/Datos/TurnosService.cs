using ClinicaVidaSana.Modelos;
using Microsoft.EntityFrameworkCore;

namespace ClinicaVidaSana.Datos
{
    public class TurnosService
    {
        private readonly ApplicationDbContext _context;

        public TurnosService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Ok, string? Error)> ValidarYCrearConsultaAsync(ConsultaMedica consulta)
        {
            // Regla: 24 horas de anticipación
            if (consulta.FechaConsulta.Date < DateTime.Today.AddDays(1))
            {
                return (false, "Los turnos deben reservarse con al menos 24 horas de anticipación.");
            }

            // Regla: bloques de 30 minutos exactos
            if (consulta.HoraConsulta.Minutes % 30 != 0 || consulta.HoraConsulta.Seconds != 0)
            {
                return (false, "La hora debe ser un bloque exacto de 30 minutos (ej: 09:00, 09:30, 10:00).");
            }

            // Regla: un paciente no puede tener más de una consulta agendada con el mismo médico el mismo día
            bool yaTieneConEseMedico = await _context.ConsultasMedicas
                .AnyAsync(c =>
                    c.PacienteId == consulta.PacienteId &&
                    c.MedicoId == consulta.MedicoId &&
                    c.FechaConsulta.Date == consulta.FechaConsulta.Date &&
                    c.EstadoConsulta == "Agendada");

            if (yaTieneConEseMedico)
            {
                return (false, "El paciente ya tiene una consulta agendada con este médico en esa fecha.");
            }

            // Regla: no se puede reservar en horario ocupado
            bool horarioOcupado = await _context.ConsultasMedicas
                .AnyAsync(c =>
                    c.MedicoId == consulta.MedicoId &&
                    c.FechaConsulta.Date == consulta.FechaConsulta.Date &&
                    c.HoraConsulta == consulta.HoraConsulta &&
                    c.EstadoConsulta == "Agendada");

            if (horarioOcupado)
            {
                return (false, "Ese horario ya está ocupado para este médico.");
            }

            // Regla: máximo 6 turnos por día por médico
            int cantidadTurnosDia = await _context.ConsultasMedicas
                .CountAsync(c =>
                    c.MedicoId == consulta.MedicoId &&
                    c.FechaConsulta.Date == consulta.FechaConsulta.Date &&
                    c.EstadoConsulta == "Agendada");

            if (cantidadTurnosDia >= 6)
            {
                return (false, "El médico ya tiene el máximo de 6 turnos para ese día.");
            }

            // Opción: validar que la hora esté dentro de los horariosDisponibles del médico
            var medico = await _context.Medicos.FindAsync(consulta.MedicoId);
            if (medico == null)
                return (false, "Médico no encontrado.");

            // Formato simple: "09:00-12:00"
            var partesHorario = medico.HorariosDisponibles.Split('-');
            if (TimeSpan.TryParse(partesHorario[0], out var inicio) &&
                TimeSpan.TryParse(partesHorario[1], out var fin))
            {
                if (consulta.HoraConsulta < inicio || consulta.HoraConsulta >= fin)
                {
                    return (false, "La hora está fuera del horario de atención del médico.");
                }
            }

            _context.ConsultasMedicas.Add(consulta);
            await _context.SaveChangesAsync();

            return (true, null);
        }
    }
}
