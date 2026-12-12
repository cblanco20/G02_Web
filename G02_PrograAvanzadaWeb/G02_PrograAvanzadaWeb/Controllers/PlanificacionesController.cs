using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class PlanificacionesController : ControladorConSesion
    {
        public PlanificacionesController(
            IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Semanal(DateTime? fecha)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var fechaSeleccionada = (fecha ?? DateTime.Today).Date;

            int diferencia =
                ((int)fechaSeleccionada.DayOfWeek + 6) % 7;

            var fechaInicio =
                fechaSeleccionada.AddDays(-diferencia);

            var fechaFin = fechaInicio.AddDays(6);

            var modelo = new PlanificacionSemanalViewModel
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin
            };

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
                    modelo.Planificaciones = await respuesta.Content
                        .ReadFromJsonAsync<List<PlanificacionItem>>()
                        ?? new List<PlanificacionItem>();
                }
                else
                {
                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo consultar la planificación semanal.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var resultado = await CargarRecetasAsync();

            if (resultado != null)
            {
                return resultado;
            }

            return View(new RegistrarPlanificacionRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            RegistrarPlanificacionRequest modelo)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    using var respuesta = await EnviarAsync(
                        HttpMethod.Post,
                        "api/Planificaciones/Registrar",
                        modelo);

                    if (EsSesionVencida(respuesta))
                    {
                        return CerrarPorVencimiento();
                    }

                    if (respuesta.IsSuccessStatusCode)
                    {
                        TempData["Exito"] =
                            "Comida planificada correctamente.";

                        return RedirectToAction(
                            nameof(Semanal),
                            new
                            {
                                fecha = modelo.Fecha?.ToString("yyyy-MM-dd")
                            });
                    }

                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo registrar la planificación.";
                }
                catch (HttpRequestException)
                {
                    TempData["Error"] =
                        "Ocurrió un error al conectar con la API.";
                }
            }

            var resultado = await CargarRecetasAsync();

            if (resultado != null)
            {
                return resultado;
            }

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int idPlanificacion)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Get,
                    $"api/Planificaciones/Consultar/{idPlanificacion}");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    TempData["ErrorOperacion"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo consultar la planificación.";

                    return RedirectToAction(nameof(Semanal));
                }

                var planificacion = await respuesta.Content
                    .ReadFromJsonAsync<PlanificacionItem>();

                if (planificacion == null)
                {
                    TempData["ErrorOperacion"] =
                        "No se encontró la planificación.";

                    return RedirectToAction(nameof(Semanal));
                }

                var modelo = new ModificarPlanificacionRequest
                {
                    IdPlanificacion = planificacion.IdPlanificacion,
                    IdReceta = planificacion.IdReceta,
                    Fecha = planificacion.Fecha,
                    TipoComida = planificacion.TipoComida
                };

                var resultado = await CargarRecetasAsync();

                if (resultado != null)
                {
                    return resultado;
                }

                return View(modelo);
            }
            catch (HttpRequestException)
            {
                TempData["ErrorOperacion"] =
                    "Ocurrió un error al conectar con la API.";

                return RedirectToAction(nameof(Semanal));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            ModificarPlanificacionRequest modelo)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var datos = new
                    {
                        modelo.IdReceta,
                        modelo.Fecha,
                        modelo.TipoComida
                    };

                    using var respuesta = await EnviarAsync(
                        HttpMethod.Put,
                        $"api/Planificaciones/Modificar/{modelo.IdPlanificacion}",
                        datos);

                    if (EsSesionVencida(respuesta))
                    {
                        return CerrarPorVencimiento();
                    }

                    if (respuesta.IsSuccessStatusCode)
                    {
                        TempData["Exito"] =
                            "Planificación modificada correctamente.";

                        return RedirectToAction(
                            nameof(Semanal),
                            new
                            {
                                fecha = modelo.Fecha?.ToString("yyyy-MM-dd")
                            });
                    }

                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo modificar la planificación.";
                }
                catch (HttpRequestException)
                {
                    TempData["Error"] =
                        "Ocurrió un error al conectar con la API.";
                }
            }

            var resultado = await CargarRecetasAsync();

            if (resultado != null)
            {
                return resultado;
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(
            int idPlanificacion,
            DateTime? fecha)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Delete,
                    $"api/Planificaciones/Eliminar/{idPlanificacion}");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] =
                        "Planificación eliminada correctamente.";
                }
                else
                {
                    TempData["ErrorOperacion"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo eliminar la planificación.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["ErrorOperacion"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return RedirectToAction(
                nameof(Semanal),
                new
                {
                    fecha = fecha?.ToString("yyyy-MM-dd")
                });
        }

        private async Task<IActionResult?> CargarRecetasAsync()
        {
            ViewBag.Recetas = new List<RecetaResumen>();
            ViewBag.RecetasGenerales = new List<RecetaResumen>();
            ViewBag.RecetasPersonales = new List<RecetaResumen>();

            try
            {
                using var respuestaCatalogo = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Recetas/Catalogo");

                if (EsSesionVencida(respuestaCatalogo))
                {
                    return CerrarPorVencimiento();
                }

                using var respuestaPersonales = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Recetas/Consultar");

                if (EsSesionVencida(respuestaPersonales))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaCatalogo.IsSuccessStatusCode &&
                    respuestaPersonales.IsSuccessStatusCode)
                {
                    var recetasGenerales = await respuestaCatalogo.Content
                        .ReadFromJsonAsync<List<RecetaResumen>>()
                        ?? new List<RecetaResumen>();

                    var recetasPersonales = await respuestaPersonales.Content
                        .ReadFromJsonAsync<List<RecetaResumen>>()
                        ?? new List<RecetaResumen>();

                    ViewBag.RecetasGenerales = recetasGenerales;
                    ViewBag.RecetasPersonales = recetasPersonales;

                    ViewBag.Recetas = recetasGenerales
                        .Concat(recetasPersonales)
                        .OrderBy(r => r.NombreReceta)
                        .ToList();
                }
                else
                {
                    TempData["Error"] =
                        "No se pudieron consultar las recetas.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return null;
        }
    }
}