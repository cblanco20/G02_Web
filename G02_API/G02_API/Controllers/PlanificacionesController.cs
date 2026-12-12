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
    public class PlanificacionesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public PlanificacionesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("Registrar")]
        public IActionResult Registrar(
            [FromBody] RegistrarPlanificacionRequest modelo)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null ||
                !int.TryParse(claim.Value, out int idUsuario))
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = new SqlConnection(
                    _configuration.GetValue<string>(
                        "Variables:ConnectionString"));

                var parametros = new DynamicParameters();

                parametros.Add("@IdUsuario", idUsuario, DbType.Int32);
                parametros.Add("@IdReceta", modelo.IdReceta, DbType.Int32);
                parametros.Add("@Fecha", modelo.Fecha, DbType.Date);
                parametros.Add("@TipoComida", modelo.TipoComida, DbType.AnsiString);

                conexion.Execute(
                    "dbo.sp_RegistrarPlanificacion",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Comida planificada correctamente."
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50001 && ex.Number <= 50004)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpGet("ConsultarSemanal")]
        public IActionResult ConsultarSemanal(
            [FromQuery] DateTime fechaInicio,
            [FromQuery] DateTime fechaFin)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null ||
                !int.TryParse(claim.Value, out int idUsuario))
            {
                return Unauthorized();
            }

            if (fechaInicio == DateTime.MinValue ||
                fechaFin == DateTime.MinValue ||
                fechaFin.Date < fechaInicio.Date)
            {
                return BadRequest(new
                {
                    mensaje = "El rango de fechas no es válido."
                });
            }

            using var conexion = new SqlConnection(
                _configuration.GetValue<string>(
                    "Variables:ConnectionString"));

            var parametros = new DynamicParameters();

            parametros.Add("@IdUsuario", idUsuario, DbType.Int32);
            parametros.Add("@FechaInicio", fechaInicio.Date, DbType.Date);
            parametros.Add("@FechaFin", fechaFin.Date, DbType.Date);

            var planificaciones = conexion.Query<PlanificacionItem>(
                "dbo.sp_ConsultarPlanificacionSemanal",
                parametros,
                commandType: CommandType.StoredProcedure).ToList();

            return Ok(planificaciones);
        }

        [HttpGet("Consultar/{idPlanificacion:int}")]
        public IActionResult Consultar(int idPlanificacion)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null ||
                !int.TryParse(claim.Value, out int idUsuario))
            {
                return Unauthorized();
            }

            using var conexion = new SqlConnection(
                _configuration.GetValue<string>(
                    "Variables:ConnectionString"));

            var parametros = new DynamicParameters();

            parametros.Add("@IdPlanificacion", idPlanificacion, DbType.Int32);
            parametros.Add("@IdUsuario", idUsuario, DbType.Int32);

            var planificacion = conexion.QueryFirstOrDefault<PlanificacionItem>(
                "dbo.sp_ConsultarPlanificacionPorId",
                parametros,
                commandType: CommandType.StoredProcedure);

            if (planificacion == null)
            {
                return NotFound(new
                {
                    mensaje = "La planificación no existe o no pertenece al usuario."
                });
            }

            return Ok(planificacion);
        }

        [HttpPut("Modificar/{idPlanificacion:int}")]
        public IActionResult Modificar(
            int idPlanificacion,
            [FromBody] ModificarPlanificacionRequest modelo)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null ||
                !int.TryParse(claim.Value, out int idUsuario))
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = new SqlConnection(
                    _configuration.GetValue<string>(
                        "Variables:ConnectionString"));

                var parametros = new DynamicParameters();

                parametros.Add("@IdPlanificacion", idPlanificacion, DbType.Int32);
                parametros.Add("@IdUsuario", idUsuario, DbType.Int32);
                parametros.Add("@IdReceta", modelo.IdReceta, DbType.Int32);
                parametros.Add("@Fecha", modelo.Fecha, DbType.Date);
                parametros.Add("@TipoComida", modelo.TipoComida, DbType.AnsiString);

                conexion.Execute(
                    "dbo.sp_ModificarPlanificacion",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Planificación modificada correctamente."
                });
            }
            catch (SqlException ex) when (ex.Number == 50005)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
            catch (SqlException ex) when
                (ex.Number >= 50001 && ex.Number <= 50004)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        [HttpDelete("Eliminar/{idPlanificacion:int}")]
        public IActionResult Eliminar(int idPlanificacion)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null ||
                !int.TryParse(claim.Value, out int idUsuario))
            {
                return Unauthorized();
            }

            try
            {
                using var conexion = new SqlConnection(
                    _configuration.GetValue<string>(
                        "Variables:ConnectionString"));

                var parametros = new DynamicParameters();

                parametros.Add("@IdPlanificacion", idPlanificacion, DbType.Int32);
                parametros.Add("@IdUsuario", idUsuario, DbType.Int32);

                conexion.Execute(
                    "dbo.sp_EliminarPlanificacion",
                    parametros,
                    commandType: CommandType.StoredProcedure);

                return Ok(new
                {
                    mensaje = "Planificación eliminada correctamente."
                });
            }
            catch (SqlException ex) when (ex.Number == 50005)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
            catch (SqlException ex) when
                (ex.Number == 50001 || ex.Number == 50002)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}