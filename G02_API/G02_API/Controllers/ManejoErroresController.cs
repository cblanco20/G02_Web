using Microsoft.AspNetCore.Mvc;
using Dapper;
using G02_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using System.Data;

namespace G02_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "2")]
    public class ManejoErroresController : Controller
    {
        private readonly IConfiguration _configuration;

        public ManejoErroresController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("Consultar")]
        public IActionResult Consultar()
        {
            var connectionString = _configuration
                .GetValue<string>("Variables:ConnectionString");

            using var conexion = new SqlConnection(connectionString);

            var errores = conexion.Query<ErrorConsulta>(
                "dbo.sp_ConsultarErrores",
                commandType: CommandType.StoredProcedure
            ).ToList();

            return Ok(errores);
        }

    }
}
