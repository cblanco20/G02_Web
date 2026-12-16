using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class DespensaController : ControladorConSesion
    {
        public DespensaController(
            IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var modelo = new DespensaViewModel();

            try
            {
                using var respuestaDespensa = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Despensa/Consultar");

                if (EsSesionVencida(respuestaDespensa))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaDespensa.IsSuccessStatusCode)
                {
                    modelo.Items = await respuestaDespensa.Content
                        .ReadFromJsonAsync<List<DespensaItem>>()
                        ?? new List<DespensaItem>();
                }
                else
                {
                    TempData["Error"] =
                        "No se pudo consultar la despensa.";
                }

                using var respuestaIngredientes = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Ingredientes/Consultar");

                if (EsSesionVencida(respuestaIngredientes))
                {
                    return CerrarPorVencimiento();
                }

                if (respuestaIngredientes.IsSuccessStatusCode)
                {
                    var ingredientes = await respuestaIngredientes.Content
                        .ReadFromJsonAsync<List<IngredienteItem>>()
                        ?? new List<IngredienteItem>();

                    var enDespensa = modelo.Items
                        .Select(i => i.IdIngrediente)
                        .ToHashSet();

                    modelo.IngredientesDisponibles = ingredientes
                        .Where(i => !enDespensa.Contains(i.IdIngrediente))
                        .OrderBy(i => i.NombreIngrediente)
                        .ToList();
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
        public async Task<IActionResult> Recetas(bool soloCompletas = false)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var modelo = new RecetasDespensaViewModel
            {
                SoloCompletas = soloCompletas
            };

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Get,
                    "api/Despensa/Recetas?soloCompletas="
                        + (soloCompletas ? "true" : "false"));

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    modelo.Recetas = await respuesta.Content
                        .ReadFromJsonAsync<List<RecetaDespensaResumen>>()
                        ?? new List<RecetaDespensaResumen>();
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

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(
            int idIngrediente,
            string? cantidad)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            if (idIngrediente <= 0)
            {
                TempData["Error"] = "Debe seleccionar un ingrediente.";
                return RedirectToAction(nameof(Index));
            }

            if (!TryLeerCantidad(cantidad, out decimal valor))
            {
                TempData["Error"] =
                    "Ingrese una cantidad válida mayor que cero.";
                return RedirectToAction(nameof(Index));
            }

            return await EjecutarAsync(
                HttpMethod.Post,
                "api/Despensa/Registrar",
                new RegistrarDespensaRequest
                {
                    IdIngrediente = idIngrediente,
                    Cantidad = valor
                },
                "No se pudo agregar el ingrediente.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(
            int idDespensa,
            string? cantidad)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            if (!TryLeerCantidad(cantidad, out decimal valor))
            {
                TempData["Error"] =
                    "Ingrese una cantidad válida mayor que cero.";
                return RedirectToAction(nameof(Index));
            }

            return await EjecutarAsync(
                HttpMethod.Put,
                $"api/Despensa/Actualizar/{idDespensa}",
                new ActualizarDespensaRequest { Cantidad = valor },
                "No se pudo actualizar la cantidad.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int idDespensa)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            return await EjecutarAsync(
                HttpMethod.Delete,
                $"api/Despensa/Eliminar/{idDespensa}",
                null,
                "No se pudo eliminar el ingrediente.");
        }

        private async Task<IActionResult> EjecutarAsync(
            HttpMethod metodo,
            string ruta,
            object? contenido,
            string errorPorDefecto)
        {
            try
            {
                using var respuesta = await EnviarAsync(
                    metodo,
                    ruta,
                    contenido);

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Exito"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "Despensa actualizada.";
                }
                else
                {
                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? errorPorDefecto;
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static bool TryLeerCantidad(
            string? texto,
            out decimal cantidad)
        {
            return decimal.TryParse(
                       texto?.Trim().Replace(',', '.'),
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out cantidad)
                   && cantidad > 0
                   && cantidad <= 99999999.99m;
        }
    }
}
