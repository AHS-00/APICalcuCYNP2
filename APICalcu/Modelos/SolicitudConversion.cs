using System.ComponentModel.DataAnnotations;

namespace APICalcu.Modelos
{
    /// <summary>
    /// Datos que envia el cliente para solicitar una conversion.
    /// </summary>
    public class SolicitudConversion
    {
        /// <summary>Valor a convertir, por ejemplo "1100" o "1F".</summary>
        [Required(ErrorMessage = "El valor a convertir es obligatorio.")]
        [StringLength(64, MinimumLength = 1, ErrorMessage = "El valor debe tener entre 1 y 64 caracteres.")]
        public string Valor { get; set; } = string.Empty;

        /// <summary>Usuario que solicita la conversion; se guarda como Creado_Por en el historial.</summary>
        [StringLength(50, ErrorMessage = "El usuario no puede superar los 50 caracteres.")]
        public string Usuario { get; set; } = "API";
    }
}
