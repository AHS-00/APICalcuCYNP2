using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APICalcu.Repositorios
{
    /// <summary>
    /// Capa de acceso a datos de las 10 funciones de conversion de la base de datos.
    /// Cada conversion exitosa se guarda en HistorialConversiones.
    /// Si el valor no es valido para la base de origen, la funcion SQL devuelve NULL
    /// y este repositorio devuelve null.
    /// </summary>
    public class ConversionesRepository
    {
        private readonly AppDbContext _contexto;
        private readonly HistorialConversionesRepository _historialRepository;
        private readonly ILogger<ConversionesRepository> _logger;

        public ConversionesRepository(
            AppDbContext contexto,
            HistorialConversionesRepository historialRepository,
            ILogger<ConversionesRepository> logger)
        {
            _contexto = contexto;
            _historialRepository = historialRepository;
            _logger = logger;
        }

        /// <summary>1. Ejecuta dbo.fn_DecimalABinario.</summary>
        public Task<ResultadoConversion?> DecimalABinario(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_DecimalABinario(@Valor) AS Value", "Decimal a binario", solicitud);

        /// <summary>2. Ejecuta dbo.fn_BinarioADecimal.</summary>
        public Task<ResultadoConversion?> BinarioADecimal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_BinarioADecimal(@Valor) AS Value", "Binario a decimal", solicitud);

        /// <summary>3. Ejecuta dbo.fn_DecimalAOctal.</summary>
        public Task<ResultadoConversion?> DecimalAOctal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_DecimalAOctal(@Valor) AS Value", "Decimal a octal", solicitud);

        /// <summary>4. Ejecuta dbo.fn_OctalADecimal.</summary>
        public Task<ResultadoConversion?> OctalADecimal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_OctalADecimal(@Valor) AS Value", "Octal a decimal", solicitud);

        /// <summary>5. Ejecuta dbo.fn_DecimalAHexadecimal.</summary>
        public Task<ResultadoConversion?> DecimalAHexadecimal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_DecimalAHexadecimal(@Valor) AS Value", "Decimal a hexadecimal", solicitud);

        /// <summary>6. Ejecuta dbo.fn_HexadecimalADecimal.</summary>
        public Task<ResultadoConversion?> HexadecimalADecimal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_HexadecimalADecimal(@Valor) AS Value", "Hexadecimal a decimal", solicitud);

        /// <summary>7. Ejecuta dbo.fn_BinarioAHexadecimal.</summary>
        public Task<ResultadoConversion?> BinarioAHexadecimal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_BinarioAHexadecimal(@Valor) AS Value", "Binario a hexadecimal", solicitud);

        /// <summary>8. Ejecuta dbo.fn_HexadecimalABinario.</summary>
        public Task<ResultadoConversion?> HexadecimalABinario(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_HexadecimalABinario(@Valor) AS Value", "Hexadecimal a binario", solicitud);

        /// <summary>9. Ejecuta dbo.fn_BinarioAOctal.</summary>
        public Task<ResultadoConversion?> BinarioAOctal(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_BinarioAOctal(@Valor) AS Value", "Binario a octal", solicitud);

        /// <summary>10. Ejecuta dbo.fn_OctalABinario.</summary>
        public Task<ResultadoConversion?> OctalABinario(SolicitudConversion solicitud) =>
            EjecutarConversion("SELECT dbo.fn_OctalABinario(@Valor) AS Value", "Octal a binario", solicitud);

        /// <summary>
        /// Ejecuta la consulta de la funcion indicada y registra el resultado en el historial.
        /// La consulta es siempre un texto fijo de este archivo (nunca viene del cliente)
        /// y el valor del usuario viaja como parametro, lo que evita la inyeccion SQL.
        /// </summary>
        private async Task<ResultadoConversion?> EjecutarConversion(
            string consultaSql, string tipoOperacion, SolicitudConversion solicitud)
        {
            var valorEntrada = solicitud.Valor.Trim();
            var parametro = new SqlParameter("@Valor", valorEntrada);

            try
            {
                var resultados = await _contexto.Database
                    .SqlQueryRaw<string?>(consultaSql, parametro)
                    .ToListAsync();

                var valorSalida = resultados.FirstOrDefault();

                if (valorSalida is null)
                {
                    _logger.LogWarning("Valor no válido para {TipoOperacion}: '{Valor}'.", tipoOperacion, valorEntrada);
                    return null;
                }

                var historial = new HistorialConversion
                {
                    Tipo_Operacion = tipoOperacion,
                    Valor_Entrada = valorEntrada,
                    Valor_Salida = valorSalida,
                    Creado_Por = string.IsNullOrWhiteSpace(solicitud.Usuario) ? "API" : solicitud.Usuario.Trim()
                };

                var idHistorial = await _historialRepository.CrearHistorialConversion(historial);

                return new ResultadoConversion
                {
                    Id_Historial = idHistorial,
                    Tipo_Operacion = tipoOperacion,
                    Valor_Entrada = valorEntrada,
                    Valor_Salida = valorSalida
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al ejecutar la conversión {TipoOperacion} con el valor '{Valor}'.", tipoOperacion, valorEntrada);
                throw;
            }
        }
    }
}
