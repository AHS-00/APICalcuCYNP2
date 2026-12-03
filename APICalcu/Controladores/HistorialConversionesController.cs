using APICalcu.Modelos;
using APICalcu.Repositorios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace APICalcu.Controladores
{
    /// <summary>
    /// Endpoints del CRUD de HistorialConversiones (un endpoint por procedimiento almacenado).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class HistorialConversionesController : ControllerBase
    {
        /// <summary>Numero de error que SQL Server asigna a los RAISERROR con mensaje propio.</summary>
        private const int ErrorDeNegocioSql = 50000;

        private readonly HistorialConversionesRepository _repository;
        private readonly ILogger<HistorialConversionesController> _logger;

        public HistorialConversionesController(
            HistorialConversionesRepository repository,
            ILogger<HistorialConversionesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>Crea un registro de historial (sp_CrearHistorialConversion).</summary>
        [HttpPost]
        public async Task<IActionResult> CrearHistorialConversion([FromBody] HistorialConversion historial)
        {
            try
            {
                historial.Id = await _repository.CrearHistorialConversion(historial);
                return CreatedAtAction(nameof(BuscarHistorialConversionPorId), new { id = historial.Id }, historial);
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>Devuelve todo el historial (sp_LeerHistorialConversiones).</summary>
        [HttpGet]
        public async Task<ActionResult<List<HistorialConversion>>> LeerHistorialConversiones()
        {
            try
            {
                return await _repository.LeerHistorialConversiones();
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>Actualiza un registro (sp_ModificarHistorialConversion).</summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> ModificarHistorialConversion(int id, [FromBody] HistorialConversion historial)
        {
            if (id != historial.Id)
            {
                return BadRequest(new { mensaje = "El Id de la ruta no coincide con el Id del registro enviado." });
            }

            try
            {
                if (await _repository.BuscarHistorialConversionPorId(id) is null)
                {
                    return NotFound(new { mensaje = $"No existe un registro de historial con Id {id}." });
                }

                await _repository.ModificarHistorialConversion(historial);
                return NoContent();
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>Elimina un registro (sp_EliminarHistorialConversion).</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarHistorialConversion(int id)
        {
            try
            {
                if (await _repository.BuscarHistorialConversionPorId(id) is null)
                {
                    return NotFound(new { mensaje = $"No existe un registro de historial con Id {id}." });
                }

                await _repository.EliminarHistorialConversion(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>Busca un registro por su Id (sp_BuscarHistorialConversionPorId).</summary>
        [HttpGet("id/{id}")]
        public async Task<ActionResult<HistorialConversion>> BuscarHistorialConversionPorId(int id)
        {
            try
            {
                var historial = await _repository.BuscarHistorialConversionPorId(id);
                if (historial is null)
                {
                    return NotFound(new { mensaje = $"No existe un registro de historial con Id {id}." });
                }
                return historial;
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>Busca registros por tipo de operación, con coincidencia parcial (sp_BuscarHistorialConversionPorTipo).</summary>
        [HttpGet("tipo/{tipoOperacion}")]
        public async Task<ActionResult<List<HistorialConversion>>> BuscarHistorialConversionPorTipo(string tipoOperacion)
        {
            try
            {
                return await _repository.BuscarHistorialConversionPorTipo(tipoOperacion);
            }
            catch (Exception ex)
            {
                return ManejarError(ex);
            }
        }

        /// <summary>
        /// Convierte una excepcion en la respuesta HTTP adecuada:
        /// 400 para errores de validacion lanzados por los procedimientos (RAISERROR)
        /// y 500 para cualquier otro error, sin exponer detalles internos.
        /// </summary>
        private ObjectResult ManejarError(Exception ex)
        {
            if (ex is SqlException sqlEx && sqlEx.Number == ErrorDeNegocioSql)
            {
                return BadRequest(new { mensaje = sqlEx.Message });
            }

            _logger.LogError(ex, "Error no controlado en HistorialConversionesController.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { mensaje = "Ocurrió un error interno al procesar la solicitud." });
        }
    }
}
