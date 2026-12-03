using System.ComponentModel.DataAnnotations;

namespace APICalcu.Modelos
{
    /// <summary>
    /// Representa un registro de la tabla HistorialConversiones.
    /// Es el contrato de datos que se intercambia entre el API y la base de datos.
    /// </summary>
    public class HistorialConversion
    {
        /// <summary>Identificador unico del registro.</summary>
        public int Id { get; set; }

        /// <summary>Nombre de la conversion realizada, por ejemplo "Binario a decimal".</summary>
        [Required(ErrorMessage = "El tipo de operación es obligatorio.")]
        [StringLength(100, ErrorMessage = "El tipo de operación no puede superar los 100 caracteres.")]
        public string Tipo_Operacion { get; set; } = string.Empty;

        /// <summary>Valor que se recibio para convertir.</summary>
        [Required(ErrorMessage = "El valor de entrada es obligatorio.")]
        [StringLength(64, ErrorMessage = "El valor de entrada no puede superar los 64 caracteres.")]
        public string Valor_Entrada { get; set; } = string.Empty;

        /// <summary>Resultado de la conversion.</summary>
        [Required(ErrorMessage = "El valor de salida es obligatorio.")]
        [StringLength(64, ErrorMessage = "El valor de salida no puede superar los 64 caracteres.")]
        public string Valor_Salida { get; set; } = string.Empty;

        /// <summary>Fecha en que se creo el registro (la asigna la base de datos).</summary>
        public DateTime Fecha_Adicion { get; set; }

        /// <summary>Usuario que creo el registro.</summary>
        [Required(ErrorMessage = "El usuario creador es obligatorio.")]
        [StringLength(50, ErrorMessage = "El usuario creador no puede superar los 50 caracteres.")]
        public string Creado_Por { get; set; } = string.Empty;

        /// <summary>Fecha de la ultima modificacion; es nula si nunca se ha editado.</summary>
        public DateTime? Fecha_Modificacion { get; set; }

        /// <summary>Usuario que realizo la ultima modificacion.</summary>
        [StringLength(50, ErrorMessage = "El usuario modificador no puede superar los 50 caracteres.")]
        public string? Modificado_Por { get; set; }
    }
}
