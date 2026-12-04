using System.ComponentModel.DataAnnotations;

namespace Prueba3_ReservaLaboratorios_Base.Models
{
    public class ReservaLaboratorio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El solicitante es obligatorio.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El solicitante debe tener entre 3 y 80 caracteres.")]
        public string Solicitante { get; set; } = string.Empty;

        [Required(ErrorMessage = "El laboratorio es obligatorio.")]
        [StringLength(60, ErrorMessage = "El laboratorio no puede superar los 60 caracteres.")]
        public string Laboratorio { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de reserva es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaReserva { get; set; }

        [Required(ErrorMessage = "El bloque es obligatorio.")]
        [Range(1, 8, ErrorMessage = "El bloque debe estar entre 1 y 8.")]
        public int Bloque { get; set; }

        [StringLength(120, ErrorMessage = "El motivo no puede superar los 120 caracteres.")]
        public string? Motivo { get; set; }

        [Display(Name = "Confirmada")]
        public bool Confirmada { get; set; }
    }
}