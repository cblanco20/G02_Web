using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class AdministradorController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdministradorController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var acceso = ValidarAcceso();

            if (acceso != null)
            {
                return acceso;
            }

            ViewBag.TotalUsuarios = "—";
            ViewBag.TotalRecetas = "—";
            ViewBag.RecetasActivas = "—";
            ViewBag.RecetasInactivas = "—";
            ViewBag.TotalCategorias = "—";
            ViewBag.TotalIngredientes = "—";

            var recetas = new List<RecetaResumen>();

            try
            {
                var cliente = _httpClientFactory.CreateClient("MealPrepAPI");

                // CONSULTAR USUARIOS
                using var solicitudUsuarios = CrearSolicitud(
                    HttpMethod.Get,
                    "api/Usuarios/Consultar");

                using var respuestaUsuarios = await cliente
                    .SendAsync(solicitudUsuarios);

                if (EsSesionVencida(respuestaUsuarios))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaUsuarios.IsSuccessStatusCode)
                {
                    var usuarios = await respuestaUsuarios.Content
                        .ReadFromJsonAsync<List<UsuarioConsulta>>();

                    ViewBag.TotalUsuarios = usuarios?.Count ?? 0;
                }
                else
                {
                    TempData["Error"] = "No se pudieron consultar los usuarios.";
                }

                // CONSULTAR RECETAS DEL ADMINISTRADOR
                using var solicitudRecetas = CrearSolicitud(
                    HttpMethod.Get,
                    "api/Recetas/ConsultarAdmin");

                using var respuestaRecetas = await cliente
                    .SendAsync(solicitudRecetas);

                if (EsSesionVencida(respuestaRecetas))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaRecetas.IsSuccessStatusCode)
                {
                    recetas = await respuestaRecetas.Content
                        .ReadFromJsonAsync<List<RecetaResumen>>()
                        ?? new List<RecetaResumen>();

                    ViewBag.TotalRecetas = recetas.Count;
                    ViewBag.RecetasActivas = recetas.Count(r => r.Activo);
                    ViewBag.RecetasInactivas = recetas.Count(r => !r.Activo);
                }
                else
                {
                    TempData["Error"] = "No se pudieron consultar las recetas.";
                }

                // CONSULTAR CATEGORÍAS
                using var solicitudCategorias = CrearSolicitud(
                    HttpMethod.Get,
                    "api/Recetas/Categorias");

                using var respuestaCategorias = await cliente
                    .SendAsync(solicitudCategorias);

                if (EsSesionVencida(respuestaCategorias))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaCategorias.IsSuccessStatusCode)
                {
                    var categorias = await respuestaCategorias.Content
                        .ReadFromJsonAsync<List<CategoriaItem>>();

                    ViewBag.TotalCategorias = categorias?.Count ?? 0;
                }
                else
                {
                    TempData["Error"] = "No se pudieron consultar las categorías.";
                }

                // CONSULTAR INGREDIENTES
                using var solicitudIngredientes = CrearSolicitud(
                    HttpMethod.Get,
                    "api/Ingredientes/Consultar");

                using var respuestaIngredientes = await cliente
                    .SendAsync(solicitudIngredientes);

                if (EsSesionVencida(respuestaIngredientes))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaIngredientes.IsSuccessStatusCode)
                {
                    var ingredientes = await respuestaIngredientes.Content
                        .ReadFromJsonAsync<List<IngredienteItem>>();

                    ViewBag.TotalIngredientes =
                        ingredientes?.Count(i => i.Activo) ?? 0;
                }
                else
                {
                    TempData["Error"] = "No se pudieron consultar los ingredientes.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Ocurrió un error al conectar con la API.";
            }

            return View(recetas
                .OrderByDescending(r => r.FechaCreacion)
                .ThenByDescending(r => r.IdReceta)
                .Take(3)
                .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Usuarios()
        {
            var acceso = ValidarAcceso();
            if (acceso != null)
            {
                return acceso;
            }

            try
            {
                using var solicitud = CrearSolicitud(HttpMethod.Get, "api/Usuarios/Consultar");
                using var respuesta = await _httpClientFactory
                    .CreateClient("MealPrepAPI")
                    .SendAsync(solicitud);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se pudieron consultar los usuarios.";
                    return View(new List<UsuarioConsulta>());
                }

                var usuarios = await respuesta.Content
                    .ReadFromJsonAsync<List<UsuarioConsulta>>();

                return View(usuarios ?? new List<UsuarioConsulta>());
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Ocurrió un error al conectar con la API.";
                return View(new List<UsuarioConsulta>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Errores(
    string? busqueda,
    DateTime? fechaDesde,
    DateTime? fechaHasta)
        {
            var acceso = ValidarAcceso();

            if (acceso != null)
            {
                return acceso;
            }

            ViewBag.Busqueda = busqueda;
            ViewBag.FechaDesde = fechaDesde?.ToString("yyyy-MM-dd");
            ViewBag.FechaHasta = fechaHasta?.ToString("yyyy-MM-dd");
            ViewBag.TotalErrores = 0;

            try
            {
                using var solicitud = CrearSolicitud(
                    HttpMethod.Get,
                    "api/ManejoErrores/Consultar");

                using var respuesta = await _httpClientFactory
                    .CreateClient("MealPrepAPI")
                    .SendAsync(solicitud);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se pudieron consultar los errores.";

                    return View(new List<ErrorConsulta>());
                }

                var errores = await respuesta.Content
                    .ReadFromJsonAsync<List<ErrorConsulta>>()
                    ?? new List<ErrorConsulta>();

                ViewBag.TotalErrores = errores.Count;

                if (fechaDesde.HasValue && fechaHasta.HasValue
                    && fechaDesde.Value.Date > fechaHasta.Value.Date)
                {
                    TempData["Error"] =
                        "La fecha inicial no puede ser mayor que la fecha final.";

                    return View(errores);
                }

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    busqueda = busqueda.Trim();

                    errores = errores.Where(e =>
                        e.Mensaje.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)
                        || e.Origen.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)
                        || (e.NombreUsuario ?? "Sin usuario asociado").Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                if (fechaDesde.HasValue)
                {
                    errores = errores.Where(e =>
                        e.FechaError.Date >= fechaDesde.Value.Date
                    ).ToList();
                }

                if (fechaHasta.HasValue)
                {
                    errores = errores.Where(e =>
                        e.FechaError.Date <= fechaHasta.Value.Date
                    ).ToList();
                }

                return View(errores);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Ocurrió un error al conectar con la API.";

                return View(new List<ErrorConsulta>());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int idUsuario, bool activo)
        {
            var acceso = ValidarAcceso();
            if (acceso != null)
            {
                return acceso;
            }

            if (idUsuario <= 0)
            {
                TempData["Error"] = "El usuario seleccionado no es válido.";
                return RedirectToAction("Usuarios");
            }

            if (idUsuario == HttpContext.Session.GetInt32("IdUsuario"))
            {
                TempData["Error"] = "No puedes modificar el estado de tu propia cuenta.";
                return RedirectToAction("Usuarios");
            }

            try
            {
                using var solicitud = CrearSolicitud(HttpMethod.Put, "api/Usuarios/CambiarEstado");
                solicitud.Content = JsonContent.Create(new
                {
                    IdUsuario = idUsuario,
                    Activo = activo
                });

                using var respuesta = await _httpClientFactory
                    .CreateClient("MealPrepAPI")
                    .SendAsync(solicitud);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] = activo
                        ? "El usuario fue activado correctamente."
                        : "El usuario fue desactivado correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se pudo cambiar el estado del usuario.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Ocurrió un error al conectar con la API.";
            }

            return RedirectToAction("Usuarios");
        }

        private IActionResult? ValidarAcceso()
        {
            if (HttpContext.Session.GetInt32("Autenticado") != 1)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            if (HttpContext.Session.GetInt32("IdRol") != 2)
            {
                return StatusCode(403);
            }

            if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString("TokenJWT")))
            {
                return CerrarPorVencimiento();
            }

            return null;
        }

        private HttpRequestMessage CrearSolicitud(HttpMethod metodo, string ruta)
        {
            var solicitud = new HttpRequestMessage(metodo, ruta);

            solicitud.Headers.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                HttpContext.Session.GetString("TokenJWT"));

            return solicitud;
        }

        private static bool EsSesionVencida(HttpResponseMessage respuesta)
        {
            return respuesta.StatusCode == HttpStatusCode.Unauthorized
                || respuesta.StatusCode == HttpStatusCode.Forbidden;
        }

        private IActionResult CerrarPorVencimiento()
        {
            HttpContext.Session.Clear();
            TempData["Error"] = "Tu sesión ha vencido. Inicia sesión nuevamente.";
            return RedirectToAction("Login", "Cuenta");
        }
    }
}
