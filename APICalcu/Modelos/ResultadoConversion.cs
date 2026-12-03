namespace APICalcu.Modelos
{
    /// <summary>
    /// Respuesta que devuelve el API despues de realizar una conversion.
    /// </summary>
    public class ResultadoConversion
    {
        /// <summary>Id del registro creado en HistorialConversiones.</summary>
        public int Id_Historial { get; set; }

        /// <summary>Nombre de la conversion realizada.</summary>
        public string Tipo_Operacion { get; set; } = string.Empty;

        /// <summary>Valor recibido.</summary>
        public string Valor_Entrada { get; set; } = string.Empty;

        /// <summary>Valor convertido.</summary>
        public string Valor_Salida { get; set; } = string.Empty;
    }
}
