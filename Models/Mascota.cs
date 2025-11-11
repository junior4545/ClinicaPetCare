using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicaPetCare.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar una especie")]
        public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar el sexo de la mascota")]
        public string Sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La raza es obligatoria")]
        public string Raza { get; set; } = string.Empty;

        [Range(0, 25, ErrorMessage = "La edad debe estar entre 0 y 25 años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El nombre del dueño es obligatorio")]
        [MinLength(3, ErrorMessage = "El nombre del dueño debe tener al menos 3 caracteres")]
        public string NombreDueno { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "Formato de teléfono inválido (ej. 88887777)")]
        public string Telefono { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Ingreso")]
        [CustomValidation(typeof(Mascota), nameof(ValidarFechaIngreso))]
        public DateTime FechaIngreso { get; set; }

        public static ValidationResult? ValidarFechaIngreso(DateTime fecha, ValidationContext context)
        {
            if (fecha > DateTime.Now)
                return new ValidationResult("La fecha de ingreso no puede ser futura.");
            return ValidationResult.Success;
        }
    }
}
