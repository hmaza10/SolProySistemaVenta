using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProySistemaVenta.Models;
using System.Text;
using X.PagedList;
using X.PagedList.Extensions;

namespace ProySistemaVenta.Controllers
{
    public class GarantiaController : Controller
    {
        // GET: Listado
        public async Task<IActionResult> Listado(int? page, string dni = "", string estado = "")
        {
            ViewBag.Mensaje = null;

            TempData.Remove("error");

            if (TempData["ok"] != null)
                ViewBag.Mensaje = "Garantía registrada correctamente.";

            List<Garantia> lista = new List<Garantia>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Garantia");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        lista = JsonConvert.DeserializeObject<List<Garantia>>(data) ?? new List<Garantia>();
                    }
                    else
                    {
                        TempData["error"] = "No se pudo obtener el listado de garantías.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            if (!string.IsNullOrEmpty(dni))
                lista = lista.Where(x => x.DetalleVenta.Venta.Cliente.Dni.Contains(dni)).ToList();

            if (!string.IsNullOrEmpty(estado))
                lista = lista.Where(x => x.Estado == estado).ToList();

            ViewBag.Dni = dni;
            ViewBag.Estado = estado;

            int pagina = page ?? 1;

            return View(lista.ToPagedList(pagina, 7));
        }

        // GET: Nuevo
        public async Task<IActionResult> Nuevo(string ok)
        {
            Garantia garantia = new Garantia
            {
                FechaSolicitud = DateTime.Today,
                Estado = "REGISTRADA",
                Codigo = "GAR000001"
            };

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Garantia/GenerarCodigo");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia.Codigo = data.Trim('"');
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            if (!string.IsNullOrEmpty(ok))
            {
                ViewBag.Mensaje = "Garantía registrada correctamente.";
            }

            ViewBag.Ventas = new List<Venta>();
            ViewBag.Detalles = new List<DetalleVenta>();
            ViewBag.DetalleSeleccionado = null;
            ViewBag.Vigente = false;

            return View(garantia);
        }

        // POST: BuscarCliente
        [HttpPost]
        public async Task<IActionResult> BuscarCliente(string dni)
        {
            Cliente? cliente = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/ClienteDni/{dni}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        cliente = JsonConvert.DeserializeObject<Cliente>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            Garantia garantia = new Garantia
            {
                FechaSolicitud = DateTime.Today,
                Estado = "REGISTRADA",
                Codigo = "GAR000001"
            };

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Garantia/GenerarCodigo");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia.Codigo = data.Trim('"');
                    }
                }
            }
            catch { }

            if (cliente == null)
            {
                ViewBag.Error = "Cliente no encontrado.";
                ViewBag.Ventas = new List<Venta>();
                ViewBag.Detalles = new List<DetalleVenta>();
                ViewBag.DetalleSeleccionado = null;
                ViewBag.Vigente = false;

                return View("Nuevo", garantia);
            }

            List<Venta> ventas = new List<Venta>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/VentasCliente/{cliente.IdCliente}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        ventas = JsonConvert.DeserializeObject<List<Venta>>(data) ?? new List<Venta>();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            ViewBag.Cliente = cliente;
            ViewBag.Ventas = ventas;
            ViewBag.Detalles = new List<DetalleVenta>();
            ViewBag.DetalleSeleccionado = null;
            ViewBag.Vigente = false;

            return View("Nuevo", garantia);
        }

        // GET: SeleccionarVenta
        public async Task<IActionResult> SeleccionarVenta(int idVenta)
        {
            Venta? venta = null;
            Cliente? cliente = null;
            List<Venta> ventas = new List<Venta>();
            List<DetalleVenta> detalles = new List<DetalleVenta>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rptaVenta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Venta/{idVenta}");

                    if (rptaVenta.IsSuccessStatusCode)
                    {
                        string data = await rptaVenta.Content.ReadAsStringAsync();
                        venta = JsonConvert.DeserializeObject<Venta>(data);
                    }

                    if (venta == null)
                        return RedirectToAction("Nuevo");

                    var rptaCliente = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Cliente/{venta.IdCliente}");

                    if (rptaCliente.IsSuccessStatusCode)
                    {
                        string data = await rptaCliente.Content.ReadAsStringAsync();
                        cliente = JsonConvert.DeserializeObject<Cliente>(data);
                    }

                    venta.Cliente = cliente!;

                    var rptaVentas = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/VentasCliente/{cliente!.IdCliente}");

                    if (rptaVentas.IsSuccessStatusCode)
                    {
                        string data = await rptaVentas.Content.ReadAsStringAsync();
                        ventas = JsonConvert.DeserializeObject<List<Venta>>(data) ?? new List<Venta>();
                    }

                    var rptaDetalles = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetallesVenta/{idVenta}");

                    if (rptaDetalles.IsSuccessStatusCode)
                    {
                        string data = await rptaDetalles.Content.ReadAsStringAsync();
                        detalles = JsonConvert.DeserializeObject<List<DetalleVenta>>(data) ?? new List<DetalleVenta>();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
                return RedirectToAction("Nuevo");
            }

            Garantia garantia = new Garantia
            {
                FechaSolicitud = DateTime.Today,
                Estado = "REGISTRADA",
                Codigo = "GAR000001"
            };

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Garantia/GenerarCodigo");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia.Codigo = data.Trim('"');
                    }
                }
            }
            catch { }

            Dictionary<int, DateTime> fechasVencimiento = new Dictionary<int, DateTime>();
            Dictionary<int, bool> garantiasVigentes = new Dictionary<int, bool>();

            foreach (DetalleVenta d in detalles)
            {
                int meses = d.Producto.GarantiaMeses + d.GarantiaExtendidaMeses;
                DateTime vence = venta!.FechaVenta.AddMonths(meses);
                fechasVencimiento.Add(d.IdDetalle, vence);
                garantiasVigentes.Add(d.IdDetalle, vence > DateTime.Today);
            }

            ViewBag.Cliente = cliente;
            ViewBag.Ventas = ventas;
            ViewBag.VentaSeleccionada = venta;
            ViewBag.Detalles = detalles;
            ViewBag.DetalleSeleccionado = null;
            ViewBag.FechasVencimiento = fechasVencimiento;
            ViewBag.GarantiasVigentes = garantiasVigentes;
            ViewBag.Vigente = false;

            return View("Nuevo", garantia);
        }

        // GET: SeleccionarDetalle
        public async Task<IActionResult> SeleccionarDetalle(int idDetalle)
        {
            DetalleVenta? detalle = null;
            Venta? venta = null;
            Cliente? cliente = null;
            List<Venta> ventas = new List<Venta>();
            List<DetalleVenta> detalles = new List<DetalleVenta>();
            bool yaRegistrada = false;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rptaDetalle = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetalleVenta/{idDetalle}");

                    if (rptaDetalle.IsSuccessStatusCode)
                    {
                        string data = await rptaDetalle.Content.ReadAsStringAsync();
                        detalle = JsonConvert.DeserializeObject<DetalleVenta>(data);
                    }

                    if (detalle == null)
                        return RedirectToAction("Nuevo");

                    var rptaVenta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Venta/{detalle.IdVenta}");

                    if (rptaVenta.IsSuccessStatusCode)
                    {
                        string data = await rptaVenta.Content.ReadAsStringAsync();
                        venta = JsonConvert.DeserializeObject<Venta>(data);
                    }

                    var rptaCliente = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Cliente/{venta!.IdCliente}");

                    if (rptaCliente.IsSuccessStatusCode)
                    {
                        string data = await rptaCliente.Content.ReadAsStringAsync();
                        cliente = JsonConvert.DeserializeObject<Cliente>(data);
                    }

                    venta.Cliente = cliente!;

                    var rptaVentas = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/VentasCliente/{cliente!.IdCliente}");

                    if (rptaVentas.IsSuccessStatusCode)
                    {
                        string data = await rptaVentas.Content.ReadAsStringAsync();
                        ventas = JsonConvert.DeserializeObject<List<Venta>>(data) ?? new List<Venta>();
                    }

                    var rptaDetalles = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetallesVenta/{venta.IdVenta}");

                    if (rptaDetalles.IsSuccessStatusCode)
                    {
                        string data = await rptaDetalles.Content.ReadAsStringAsync();
                        detalles = JsonConvert.DeserializeObject<List<DetalleVenta>>(data) ?? new List<DetalleVenta>();
                    }

                    var rptaExiste = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Existe/{idDetalle}");

                    if (rptaExiste.IsSuccessStatusCode)
                    {
                        string data = await rptaExiste.Content.ReadAsStringAsync();
                        yaRegistrada = JsonConvert.DeserializeObject<bool>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
                return RedirectToAction("Nuevo");
            }

            int meses = detalle!.Producto.GarantiaMeses + detalle.GarantiaExtendidaMeses;
            DateTime fechaVencimiento = venta!.FechaVenta.AddMonths(meses);
            bool vigente = fechaVencimiento > DateTime.Today;

            Garantia garantia = new Garantia
            {
                FechaSolicitud = DateTime.Today,
                Estado = "REGISTRADA",
                Codigo = "GAR000001",
                IdDetalle = detalle.IdDetalle,
                DetalleVenta = detalle
            };

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Garantia/GenerarCodigo");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia.Codigo = data.Trim('"');
                    }
                }
            }
            catch { }

            Dictionary<int, DateTime> fechasVencimiento = new Dictionary<int, DateTime>();
            Dictionary<int, bool> garantiasVigentes = new Dictionary<int, bool>();

            foreach (DetalleVenta d in detalles)
            {
                int m = d.Producto.GarantiaMeses + d.GarantiaExtendidaMeses;
                DateTime fecha = venta.FechaVenta.AddMonths(m);
                fechasVencimiento.Add(d.IdDetalle, fecha);
                garantiasVigentes.Add(d.IdDetalle, fecha > DateTime.Today);
            }

            ViewBag.Cliente = cliente;
            ViewBag.Ventas = ventas;
            ViewBag.VentaSeleccionada = venta;
            ViewBag.Detalles = detalles;
            ViewBag.DetalleSeleccionado = detalle;
            ViewBag.FechaCompra = venta.FechaVenta;
            ViewBag.FechaRegistroGarantia = DateTime.Today;
            ViewBag.FechaVencimiento = fechaVencimiento;
            ViewBag.FechasVencimiento = fechasVencimiento;
            ViewBag.GarantiasVigentes = garantiasVigentes;
            ViewBag.Vigente = vigente;
            ViewBag.YaRegistrada = yaRegistrada;

            if (venta.Estado.ToUpper() == "ANULADO")
                ViewBag.Error = "No es posible registrar garantía porque la venta fue anulada.";

            if (!vigente)
                ViewBag.Error = "La garantía del producto ya venció.";

            if (yaRegistrada)
                ViewBag.Error = "Este producto ya tiene una garantía registrada.";

            return View("Nuevo", garantia);
        }

        // POST: Registrar
        [HttpPost]
        public async Task<IActionResult> Registrar(Garantia garantia)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rptaDetalle = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetalleVenta/{garantia.IdDetalle}");

                    if (!rptaDetalle.IsSuccessStatusCode)
                    {
                        ViewBag.Error = "No se pudo obtener el detalle de la venta.";
                        return View("Nuevo", garantia);
                    }

                    string dataDetalle = await rptaDetalle.Content.ReadAsStringAsync();

                    DetalleVenta? detalle = JsonConvert.DeserializeObject<DetalleVenta>(dataDetalle);

                    if (detalle == null)
                    {
                        ViewBag.Error = "No se encontró el detalle de la venta.";
                        return View("Nuevo", garantia);
                    }

                    var rptaVenta = await httpClient.GetAsync(
                        $"https://localhost:7230/api/Garantia/Venta/{detalle.IdVenta}"
                    );

                    if (!rptaVenta.IsSuccessStatusCode)
                    {
                        ViewBag.Error = "No se pudo obtener la venta.";
                        return View("Nuevo", garantia);
                    }

                    string dataVenta = await rptaVenta.Content.ReadAsStringAsync();

                    Venta? venta = JsonConvert.DeserializeObject<Venta>(dataVenta);

                    if (venta == null)
                    {
                        ViewBag.Error = "No se encontró la venta.";
                        return View("Nuevo", garantia);
                    }

                    int meses = detalle.Producto.GarantiaMeses + detalle.GarantiaExtendidaMeses;

                    DateTime fechaVencimiento = venta.FechaVenta.AddMonths(meses);

                    var body = new
                    {
                        IdDetalle = garantia.IdDetalle,
                        Motivo = garantia.Motivo,
                        Observaciones = garantia.Observaciones
                    };

                    StringContent contenido = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    var rpta = await httpClient.PostAsync("https://localhost:7230/api/Garantia", contenido);

                    if (rpta.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Nuevo", new { ok = 1 });
                    }

                    string resultado = await rpta.Content.ReadAsStringAsync();
                    ViewBag.Error = resultado.Trim('"');
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error de conexión con el servidor: " + ex.Message;
            }

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    if (garantia.IdDetalle <= 0)
                    {
                        ViewBag.Ventas = new List<Venta>();
                        ViewBag.Detalles = new List<DetalleVenta>();
                        return View("Nuevo", garantia);
                    }

                    var rptaDetalle = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetalleVenta/{garantia.IdDetalle}");
                    DetalleVenta? detalle = null;

                    if (rptaDetalle.IsSuccessStatusCode)
                    {
                        string data = await rptaDetalle.Content.ReadAsStringAsync();
                        detalle = JsonConvert.DeserializeObject<DetalleVenta>(data);
                    }

                    if (detalle == null)
                    {
                        ViewBag.Ventas = new List<Venta>();
                        ViewBag.Detalles = new List<DetalleVenta>();
                        return View("Nuevo", garantia);
                    }

                    var rptaVenta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Venta/{detalle.IdVenta}");
                    Venta? venta = null;

                    if (rptaVenta.IsSuccessStatusCode)
                    {
                        string data = await rptaVenta.Content.ReadAsStringAsync();
                        venta = JsonConvert.DeserializeObject<Venta>(data);
                    }

                    var rptaCliente = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Cliente/{venta!.IdCliente}");
                    Cliente? cliente = null;

                    if (rptaCliente.IsSuccessStatusCode)
                    {
                        string data = await rptaCliente.Content.ReadAsStringAsync();
                        cliente = JsonConvert.DeserializeObject<Cliente>(data);
                    }

                    venta.Cliente = cliente!;

                    var rptaVentas = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/VentasCliente/{cliente!.IdCliente}");
                    List<Venta> ventas = new List<Venta>();

                    if (rptaVentas.IsSuccessStatusCode)
                    {
                        string data = await rptaVentas.Content.ReadAsStringAsync();
                        ventas = JsonConvert.DeserializeObject<List<Venta>>(data) ?? new List<Venta>();
                    }

                    var rptaDetalles = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetallesVenta/{venta.IdVenta}");
                    List<DetalleVenta> detalles = new List<DetalleVenta>();

                    if (rptaDetalles.IsSuccessStatusCode)
                    {
                        string data = await rptaDetalles.Content.ReadAsStringAsync();
                        detalles = JsonConvert.DeserializeObject<List<DetalleVenta>>(data) ?? new List<DetalleVenta>();
                    }

                    int meses = detalle.Producto.GarantiaMeses + detalle.GarantiaExtendidaMeses;
                    DateTime fechaVencimiento = venta.FechaVenta.AddMonths(meses);
                    bool vigente = fechaVencimiento > DateTime.Today;

                    var rptaExiste = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/Existe/{detalle.IdDetalle}");
                    bool yaRegistrada = false;

                    if (rptaExiste.IsSuccessStatusCode)
                    {
                        string data = await rptaExiste.Content.ReadAsStringAsync();
                        yaRegistrada = JsonConvert.DeserializeObject<bool>(data);
                    }

                    ViewBag.Cliente = cliente;
                    ViewBag.Ventas = ventas;
                    ViewBag.VentaSeleccionada = venta;
                    ViewBag.Detalles = detalles;
                    ViewBag.DetalleSeleccionado = detalle;
                    ViewBag.FechaCompra = venta.FechaVenta;
                    ViewBag.FechaRegistroGarantia = DateTime.Today;
                    ViewBag.FechaVencimiento = fechaVencimiento;
                    ViewBag.Vigente = vigente;
                    ViewBag.YaRegistrada = yaRegistrada;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error de conexión con el servidor: " + ex.Message;
                ViewBag.Ventas = new List<Venta>();
                ViewBag.Detalles = new List<DetalleVenta>();
            }

            return View("Nuevo", garantia);
        }

        // GET: Detalle
        public async Task<IActionResult> Detalle(int id)
        {
            Garantia? garantia = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/DetalleCompleto/{id}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia = JsonConvert.DeserializeObject<Garantia>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            if (garantia == null)
                return RedirectToAction("Listado");

            return View(garantia);
        }

        // GET: Estado
        public async Task<IActionResult> Estado(int id)
        {
            Garantia? garantia = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Garantia/{id}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        garantia = JsonConvert.DeserializeObject<Garantia>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            if (garantia == null)
                return RedirectToAction("Listado");

            return View(garantia);
        }

        // POST: GuardarEstado
        [HttpPost]
        public async Task<IActionResult> GuardarEstado(int idGarantia, string estado)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var body = new { Estado = estado };

                    StringContent contenido = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    var rpta = await httpClient.PutAsync($"https://localhost:7230/api/Garantia/Estado/{idGarantia}", contenido);

                    if (!rpta.IsSuccessStatusCode)
                    {
                        string resultado = await rpta.Content.ReadAsStringAsync();
                        TempData["error"] = resultado.Trim('"');
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            return RedirectToAction("Listado");
        }
    }
}