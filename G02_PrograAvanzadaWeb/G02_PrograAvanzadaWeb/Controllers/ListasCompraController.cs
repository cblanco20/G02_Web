using G02_PrograAvanzadaWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace G02_PrograAvanzadaWeb.Controllers
{
    public class ListasCompraController : ControladorConSesion
    {
        public ListasCompraController(
            IHttpClientFactory httpClientFactory)
            : base(httpClientFactory)
        {
        }

        [HttpGet]
        public IActionResult Generar(
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var hoy = DateTime.Today;

            var lunes = hoy.AddDays(
                -(((int)hoy.DayOfWeek + 6) % 7));

            var modelo = new GenerarListaCompraRequest
            {
                FechaInicio = (fechaInicio ?? lunes).Date,
                FechaFin = (fechaFin ?? lunes.AddDays(6)).Date
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generar(
            GenerarListaCompraRequest modelo)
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
                        "api/ListasCompra/Generar",
                        modelo);

                    if (EsSesionVencida(respuesta))
                    {
                        return CerrarPorVencimiento();
                    }

                    if (respuesta.IsSuccessStatusCode)
                    {
                        var datos = await respuesta.Content
                            .ReadFromJsonAsync<GenerarListaCompraRespuesta>();

                        TempData["Exito"] =
                            datos?.Mensaje
                            ?? "Lista de compras generada correctamente.";

                        if (datos != null && datos.IdLista > 0)
                        {
                            return RedirectToAction(
                                nameof(Detalle),
                                new { id = datos.IdLista });
                        }

                        return RedirectToAction(nameof(Index));
                    }

                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo generar la lista de compras.";
                }
                catch (HttpRequestException)
                {
                    TempData["Error"] =
                        "Ocurrió un error al conectar con la API.";
                }
            }

            return View(modelo);
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            var listas = new List<ListaCompraResumen>();

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Get,
                    "api/ListasCompra/Consultar");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    listas = await respuesta.Content
                        .ReadFromJsonAsync<List<ListaCompraResumen>>()
                        ?? new List<ListaCompraResumen>();
                }
                else
                {
                    TempData["Error"] =
                        "No se pudieron consultar las listas de compras.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return View(listas);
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
                    $"api/ListasCompra/Detalle/{id}");

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (respuesta.IsSuccessStatusCode)
                {
                    var lista = await respuesta.Content
                        .ReadFromJsonAsync<ListaCompraDetalle>();

                    if (lista != null)
                    {
                        return View(lista);
                    }
                }

                TempData["Error"] =
                    "La lista de compras no existe o no se pudo consultar.";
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
        public async Task<IActionResult> MarcarComprado(
            int idLista,
            int idDetalle,
            bool comprado)
        {
            var acceso = ValidarAcceso(1);

            if (acceso != null)
            {
                return acceso;
            }

            try
            {
                using var respuesta = await EnviarAsync(
                    HttpMethod.Put,
                    $"api/ListasCompra/Comprado/{idDetalle}",
                    new MarcarCompradoRequest { Comprado = comprado });

                if (EsSesionVencida(respuesta))
                {
                    return CerrarPorVencimiento();
                }

                if (!respuesta.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await LeerMensajeAsync(respuesta)
                        ?? "No se pudo actualizar el ingrediente.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Ocurrió un error al conectar con la API.";
            }

            return RedirectToAction(
                nameof(Detalle),
                new { id = idLista });
        }
    }
}