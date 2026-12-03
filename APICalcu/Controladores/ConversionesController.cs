using APICalcu.Modelos;
using APICalcu.Repositorios;
using Microsoft.AspNetCore.Mvc;

namespace APICalcu.Controladores
{
    /// <summary>
    /// Endpoints de las 10 funciones de conversion de la base de datos (un endpoint por funcion).
    /// Cada conversion exitosa queda registrada en HistorialConversiones.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ConversionesController : ControllerBase
    {
        private readonly ConversionesRepository _repository;
        private readonly ILogger<ConversionesController> _logger;

        public ConversionesController(ConversionesRepository repository, ILogger<ConversionesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>1. Convierte un número decimal a binario (fn_DecimalABinario).</summary>
        [HttpPost("DecimalABinario")]
        public Task<ActionResult<ResultadoConversion>> DecimalABinario([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.DecimalABinario(solicitud), "decimal entero no negativo");

        /// <summary>2. Convierte un número binario a decimal (fn_BinarioADecimal).</summary>
        [HttpPost("BinarioADecimal")]
        public Task<ActionResult<ResultadoConversion>> BinarioADecimal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.BinarioADecimal(solicitud), "binario (solo 0 y 1)");

        /// <summary>3. Convierte un número decimal a octal (fn_DecimalAOctal).</summary>
        [HttpPost("DecimalAOctal")]
        public Task<ActionResult<ResultadoConversion>> DecimalAOctal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.DecimalAOctal(solicitud), "decimal entero no negativo");

        /// <summary>4. Convierte un número octal a decimal (fn_OctalADecimal).</summary>
        [HttpPost("OctalADecimal")]
        public Task<ActionResult<ResultadoConversion>> OctalADecimal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.OctalADecimal(solicitud), "octal (dígitos del 0 al 7)");

        /// <summary>5. Convierte un número decimal a hexadecimal (fn_DecimalAHexadecimal).</summary>
        [HttpPost("DecimalAHexadecimal")]
        public Task<ActionResult<ResultadoConversion>> DecimalAHexadecimal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.DecimalAHexadecimal(solicitud), "decimal entero no negativo");

        /// <summary>6. Convierte un número hexadecimal a decimal (fn_HexadecimalADecimal).</summary>
        [HttpPost("HexadecimalADecimal")]
        public Task<ActionResult<ResultadoConversion>> HexadecimalADecimal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.HexadecimalADecimal(solicitud), "hexadecimal (0-9 y A-F)");

        /// <summary>7. Convierte un número binario a hexadecimal (fn_BinarioAHexadecimal).</summary>
        [HttpPost("BinarioAHexadecimal")]
        public Task<ActionResult<ResultadoConversion>> BinarioAHexadecimal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.BinarioAHexadecimal(solicitud), "binario (solo 0 y 1)");

        /// <summary>8. Convierte un número hexadecimal a binario (fn_HexadecimalABinario).</summary>
        [HttpPost("HexadecimalABinario")]
        public Task<ActionResult<ResultadoConversion>> HexadecimalABinario([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.HexadecimalABinario(solicitud), "hexadecimal (0-9 y A-F)");

        /// <summary>9. Convierte un número binario a octal (fn_BinarioAOctal).</summary>
        [HttpPost("BinarioAOctal")]
        public Task<ActionResult<ResultadoConversion>> BinarioAOctal([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.BinarioAOctal(solicitud), "binario (solo 0 y 1)");

        /// <summary>10. Convierte un número octal a binario (fn_OctalABinario).</summary>
        [HttpPost("OctalABinario")]
        public Task<ActionResult<ResultadoConversion>> OctalABinario([FromBody] SolicitudConversion solicitud) =>
            Responder(() => _repository.OctalABinario(solicitud), "octal (dígitos del 0 al 7)");

        /// <summary>
        /// Ejecuta la conversion y arma la respuesta: 200 con el resultado,
        /// 400 si el valor no es valido para la base de origen y 500 ante un error inesperado.
        /// </summary>
        private async Task<ActionResult<ResultadoConversion>> Responder(
            Func<Task<ResultadoConversion?>> conversion, string formatoEsperado)
        {
            try
            {
                var resultado = await conversion();
                if (resultado is null)
                {
                    return BadRequest(new { mensaje = $"El valor ingresado no es un número {formatoEsperado} válido." });
                }
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error no controlado en ConversionesController.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { mensaje = "Ocurrió un error interno al realizar la conversión." });
            }
        }
    }
}
