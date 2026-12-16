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
    public class ListasCompraController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ListasCompraController(IConfiguration configuration)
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

        [HttpPost("Generar")]
        public async Task<IActionResult> Generar(
            [FromBody] GenerarListaCompraRequest modelo)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = CrearConexion();

                var parametros = new DynamicParameters();

                parametros.Add("@IdUsuario", idUsuario.Value, DbType.Int32);
                parametros.Add("@FechaInicio", modelo.FechaInicio, DbType.Date);
                parametros.Add("@FechaFin", modelo.FechaFin, DbType.Date);
                parametros.Add(
                    "@Nombre",
                    string.IsNullOrWhiteSpace(modelo.Nombre)
                        ? null
                        : modelo.Nombre.Trim(),
                    DbType.AnsiString);

                int idLista = await conexion.QuerySingleAsync<int>(
                    "dbo.sp_GenerarListaCompra",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    idLista,
                    mensaje = "Lista de compras generada correctamente."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50060 && ex.Number <= 50064)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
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

            var listas = await conexion.QueryAsync<ListaCompraResumen>(
                "dbo.sp_ConsultarListasCompra",
                new { IdUsuario = idUsuario.Value },
                commandType: CommandType.StoredProcedure);

            return Ok(listas);
        }

        [HttpGet("Detalle/{idLista:int}")]
        public async Task<IActionResult> Detalle(int idLista)
        {
            int? idUsuario = ObtenerIdUsuario();

            if (idUsuario == null)
            {
                return Unauthorized();
            }

            using var conexion = CrearConexion();

            using var resultado = await conexion.QueryMultipleAsync(
                "dbo.sp_ConsultarDetalleListaCompra",
                new { IdLista = idLista, IdUsuario = idUsuario.Value },
                commandType: CommandType.StoredProcedure);

            var lista = await resultado
                .ReadFirstOrDefaultAsync<ListaCompraDetalle>();

            if (lista == null)
            {
                return NotFound(new
                {
                    mensaje = "La lista de compras no existe."
                });
            }

            lista.Items = (await resultado
                .ReadAsync<ListaCompraDetalleItem>())
                .ToList();

            return Ok(lista);
        }

        [HttpPut("Comprado/{idDetalle:int}")]
        public async Task<IActionResult> MarcarComprado(
            int idDetalle,
            [FromBody] MarcarCompradoRequest modelo)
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
                    "dbo.sp_MarcarIngredienteComprado",
                    new
                    {
                        IdDetalle = idDetalle,
                        IdUsuario = idUsuario.Value,
                        modelo.Comprado
                    },
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = modelo.Comprado
                        ? "Ingrediente marcado como comprado."
                        : "Ingrediente marcado como pendiente."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50060 && ex.Number <= 50064)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}