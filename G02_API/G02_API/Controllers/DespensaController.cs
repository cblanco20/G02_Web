using Dapper;
using G02_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace G02_API.Controllers
{
    [Authorize(Roles = "1")]
    [ApiController]
    [Route("api/[controller]")]
    public class DespensaController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DespensaController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection CrearConexion()
        {
            return new SqlConnection(
                _configuration.GetValue<string>(
                    "Variables:ConnectionString"));
        }

        private int? ObtenerIdUsuario()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null && int.TryParse(claim.Value, out int id))
            {
                return id;
            }

            return null;
        }

        [HttpGet("Consultar")]
        public async Task<IActionResult> Consultar()
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            using var conexion = CrearConexion();

            var items = await conexion.QueryAsync<DespensaItem>(
                "dbo.sp_ConsultarDespensa",
                new { IdUsuario = idUsuario.Value },
                commandType: CommandType.StoredProcedure);

            return Ok(items);
        }

        [HttpGet("Recetas")]
        public async Task<IActionResult> Recetas(
    [FromQuery] bool soloCompletas = false)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            using var conexion = CrearConexion();

            var recetas = await conexion.QueryAsync<RecetaDespensaResumen>(
                "dbo.sp_ConsultarRecetasPorDespensa",
                new
                {
                    IdUsuario = idUsuario.Value,
                    SoloCompletas = soloCompletas
                },
                commandType: CommandType.StoredProcedure);

            return Ok(recetas);
        }

        [HttpPost("Registrar")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistrarDespensaRequest modelo)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = CrearConexion();

                await conexion.ExecuteAsync(
                    "dbo.sp_RegistrarDespensa",
                    new
                    {
                        IdUsuario = idUsuario.Value,
                        modelo.IdIngrediente,
                        modelo.Cantidad
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Ingrediente agregado a la despensa."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50050 && ex.Number <= 50054)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("Actualizar/{idDespensa:int}")]
        public async Task<IActionResult> Actualizar(
            int idDespensa,
            [FromBody] ActualizarDespensaRequest modelo)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = CrearConexion();

                await conexion.ExecuteAsync(
                    "dbo.sp_ActualizarDespensa",
                    new
                    {
                        IdDespensa = idDespensa,
                        IdUsuario = idUsuario.Value,
                        modelo.Cantidad
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Cantidad actualizada correctamente."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50050 && ex.Number <= 50054)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("Eliminar/{idDespensa:int}")]
        public async Task<IActionResult> Eliminar(int idDespensa)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = CrearConexion();

                await conexion.ExecuteAsync(
                    "dbo.sp_EliminarDespensa",
                    new
                    {
                        IdDespensa = idDespensa,
                        IdUsuario = idUsuario.Value
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Ingrediente eliminado de la despensa."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50050 && ex.Number <= 50054)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
