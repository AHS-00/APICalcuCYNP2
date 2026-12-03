using System.Data;
using APICalcu.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APICalcu.Repositorios
{
    /// <summary>
    /// Capa de acceso a datos del CRUD de HistorialConversiones.
    /// Cada metodo ejecuta un procedimiento almacenado; los errores se registran
    /// en el log y se relanzan para que el controlador responda al cliente.
    /// </summary>
    public class HistorialConversionesRepository
    {
        private readonly AppDbContext _contexto;
        private readonly ILogger<HistorialConversionesRepository> _logger;

        public HistorialConversionesRepository(AppDbContext contexto, ILogger<HistorialConversionesRepository> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        /// <summary>
        /// Inserta un registro con sp_CrearHistorialConversion y devuelve el Id generado.
        /// </summary>
        public async Task<int> CrearHistorialConversion(HistorialConversion historial)
        {
            var parametroId = new SqlParameter("@Id", SqlDbType.Int) { Direction = ParameterDirection.Output };
            var parametros = new[]
            {
                new SqlParameter("@Tipo_Operacion", historial.Tipo_Operacion),
                new SqlParameter("@Valor_Entrada", historial.Valor_Entrada),
                new SqlParameter("@Valor_Salida", historial.Valor_Salida),
                new SqlParameter("@Creado_Por", historial.Creado_Por),
                parametroId
            };

            try
            {
                await _contexto.Database.ExecuteSqlRawAsync(
                    "EXEC sp_CrearHistorialConversion @Tipo_Operacion, @Valor_Entrada, @Valor_Salida, @Creado_Por, @Id OUTPUT",
                    parametros);

                return (int)parametroId.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el registro de historial ({TipoOperacion}).", historial.Tipo_Operacion);
                throw;
            }
        }

        /// <summary>
        /// Devuelve todo el historial con sp_LeerHistorialConversiones.
        /// </summary>
        public async Task<List<HistorialConversion>> LeerHistorialConversiones()
        {
            try
            {
                return await _contexto.HistorialConversiones
                    .FromSqlRaw("EXEC sp_LeerHistorialConversiones")
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al leer el historial de conversiones.");
                throw;
            }
        }

        /// <summary>
        /// Busca un registro por su Id con sp_BuscarHistorialConversionPorId; devuelve null si no existe.
        /// </summary>
        public async Task<HistorialConversion?> BuscarHistorialConversionPorId(int id)
        {
            var parametro = new SqlParameter("@Id", id);

            try
            {
                var resultado = await _contexto.HistorialConversiones
                    .FromSqlRaw("EXEC sp_BuscarHistorialConversionPorId @Id", parametro)
                    .ToListAsync();

                return resultado.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar el registro de historial con Id {Id}.", id);
                throw;
            }
        }

        /// <summary>
        /// Busca registros cuyo tipo de operacion contenga el texto indicado (sp_BuscarHistorialConversionPorTipo).
        /// </summary>
        public async Task<List<HistorialConversion>> BuscarHistorialConversionPorTipo(string tipoOperacion)
        {
            var parametro = new SqlParameter("@Tipo_Operacion", tipoOperacion);

            try
            {
                return await _contexto.HistorialConversiones
                    .FromSqlRaw("EXEC sp_BuscarHistorialConversionPorTipo @Tipo_Operacion", parametro)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al buscar el historial por tipo de operación '{TipoOperacion}'.", tipoOperacion);
                throw;
            }
        }

        /// <summary>
        /// Actualiza un registro con sp_ModificarHistorialConversion.
        /// </summary>
        public async Task ModificarHistorialConversion(HistorialConversion historial)
        {
            var parametros = new[]
            {
                new SqlParameter("@Id", historial.Id),
                new SqlParameter("@Tipo_Operacion", historial.Tipo_Operacion),
                new SqlParameter("@Valor_Entrada", historial.Valor_Entrada),
                new SqlParameter("@Valor_Salida", historial.Valor_Salida),
                new SqlParameter("@Modificado_Por", (object?)historial.Modificado_Por ?? DBNull.Value)
            };

            try
            {
                await _contexto.Database.ExecuteSqlRawAsync(
                    "EXEC sp_ModificarHistorialConversion @Id, @Tipo_Operacion, @Valor_Entrada, @Valor_Salida, @Modificado_Por",
                    parametros);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al modificar el registro de historial con Id {Id}.", historial.Id);
                throw;
            }
        }

        /// <summary>
        /// Elimina un registro con sp_EliminarHistorialConversion.
        /// </summary>
        public async Task EliminarHistorialConversion(int id)
        {
            var parametro = new SqlParameter("@Id", id);

            try
            {
                await _contexto.Database.ExecuteSqlRawAsync("EXEC sp_EliminarHistorialConversion @Id", parametro);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el registro de historial con Id {Id}.", id);
                throw;
            }
        }
    }
}
