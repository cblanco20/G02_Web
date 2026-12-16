using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class CatalogoController : ControladorConSesion
    {
        public CatalogoController(
            IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? idCategoria,
            string? busqueda)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var modelo = new RecetasIndexViewModel
            {
                IdCategoria = idCategoria,
                Busqueda = busqueda
            };

            try
            {
                var filtros = new List<string>();

                if (idCategoria.HasValue && idCategoria.Value > 0)
                {
                    filtros.Add(
                        "idCategoria=" + idCategoria.Value);
                }

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    filtros.Add(
                        "busqueda=" +
                        Uri.EscapeDataString(busqueda.Trim()));
                }

                string ruta = "api/Recetas/Catalogo";

                if (filtros.Count > 0)
                {
                    ruta += "?" + string.Join("&", filtros);
                }

                using var respuestaRecetas = await EnviarAsync(
                    HttpMethod.Get,
                    ruta);

                if (EsSesionVencida(respuestaRecetas))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaRecetas.IsSuccessStatusCode)
                {
                    modelo.Recetas = await respuestaRecetas.Content
                        .ReadFromJsonAsync<List<RecetaResumen>>()
                        ?? new List<RecetaResumen>();
                }
                else
                {
                    TempData["Error"] =
                        "No se pudo consultar el catálogo.";
                }

                using var respuestaCategorias = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Recetas/Categorias");

                if (EsSesionVencida(respuestaCategorias))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaCategorias.IsSuccessStatusCode)
                {
                    modelo.Categorias = await respuestaCategorias.Content
                        .ReadFromJsonAsync<List<CategoriaItem>>()
                        ?? new List<CategoriaItem>();
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return View(
                "~/Views/Recetas/Catalogo.cshtml",
                modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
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
                    "api/Recetas/Catalogo/" + id);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    var receta = await respuesta.Content
                        .ReadFromJsonAsync<RecetaDetalleItem>();

                    if (receta != null)
                    {
                        return View(
                            "~/Views/Recetas/DetalleCatalogo.cshtml",
                            receta);
                    }
                }

                TempData["Error"] =
                    "La receta no está disponible.";
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarFavorito(
    int idReceta,
    string? volverA)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Post,
                    "api/Recetas/Favoritos/Alternar/" + idReceta);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "Favoritos actualizados.";
                }
                else
                {
                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo actualizar favoritos.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            if (!string.IsNullOrWhiteSpace(volverA)
                && Url.IsLocalUrl(volverA))
            {
                return LocalRedirect(volverA);
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Favoritos()
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var recetas = new List<RecetaResumen>();

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Recetas/Favoritos");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    recetas = await respuesta.Content
                        .ReadFromJsonAsync<List<RecetaResumen>>()
                        ?? new List<RecetaResumen>();
                }
                else
                {
                    TempData["Error"] =
                        "No se pudieron consultar los favoritos.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return View(
                "~/Views/Recetas/Favoritos.cshtml",
                recetas);
        }
    }
}