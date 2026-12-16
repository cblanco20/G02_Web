using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class UsuarioController : ControladorConSesion
    {
        public UsuarioController(
            IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Verificar sesión activa y rol de usuario.
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            // Obtener las fechas de la semana actual.
            var fechaActual = DateTime.Today;

            int diferencia =
                ((int)fechaActual.DayOfWeek + 6) % 7;

            var fechaInicio =
                fechaActual.AddDays(-diferencia);

            var fechaFin = fechaInicio.AddDays(6);

            // Inicializar los datos de planificación.
            ViewBag.TotalComidasPlanificadas = 0;
            ViewBag.Planificaciones = new List<PlanificacionItem>();
            ViewBag.ErrorPlanificacion = null;

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Get,
                    $"api/Planificaciones/ConsultarSemanal" +
                    $"?fechaInicio={fechaInicio:yyyy-MM-dd}" +
                    $"&fechaFin={fechaFin:yyyy-MM-dd}");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    var planificaciones = await respuesta.Content
                        .ReadFromJsonAsync<List<PlanificacionItem>>()
                        ?? new List<PlanificacionItem>();

                    
                    ViewBag.TotalComidasPlanificadas =
                        planificaciones.Count;

                    
                    ViewBag.Planificaciones = planificaciones
                        .Where(p => p.Fecha.Date >= fechaActual)
                        .OrderBy(p => p.Fecha)
                        .ThenBy(p => p.TipoComida switch
                        {
                            "Desayuno" => 1,
                            "Almuerzo" => 2,
                            "Cena" => 3,
                            "Snack" => 4,
                            _ => 5
                        })
                        .Take(3)
                        .ToList();
                }
                else
                {
                    ViewBag.ErrorPlanificacion =
                        "No se pudo consultar la planificación.";
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorPlanificacion =
                    "Ocurrió un error al conectar con la API.";
            }

            var favoritos = await ConsultarListaAsync<RecetaResumen>(
    "api/Recetas/Favoritos");

            var despensa = await ConsultarListaAsync<DespensaItem>(
                "api/Despensa/Consultar");

            var listas = await ConsultarListaAsync<ListaCompraResumen>(
                "api/ListasCompra/Consultar");

            ViewBag.TotalFavoritos = favoritos?.Count;
            ViewBag.TotalDespensa = despensa?.Count;
            ViewBag.TotalListas = listas?.Count;
            ViewBag.ErrorLista = listas == null;

            var reciente = listas?
                .OrderByDescending(l => l.FechaCreacion)
                .FirstOrDefault();

            if (reciente != null)
            {
                ViewBag.ListaReciente = reciente;

                try
                {
                    using var respuesta = await EnviarAsync(
                        HttpMethod.Get,
                        $"api/ListasCompra/Detalle/{reciente.IdLista}");

                    if (respuesta.IsSuccessStatusCode)
                    {
                        ViewBag.DetalleLista = await respuesta.Content
                            .ReadFromJsonAsync<ListaCompraDetalle>();
                    }
                }
                catch (HttpRequestException)
                {
                    ViewBag.ErrorLista = true;
                }
            }

            return View();
        }
        private async Task<List<T>?> ConsultarListaAsync<T>(string ruta)
        {
            try
            {
                using var respuesta = await EnviarAsync(HttpMethod.Get, ruta);

                return respuesta.IsSuccessStatusCode
                    ? await respuesta.Content.ReadFromJsonAsync<List<T>>()
                    : null;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }
    }
}