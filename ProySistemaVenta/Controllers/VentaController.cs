using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProySistemaVenta.Models;
using System.Text;
using X.PagedList;
using X.PagedList.Extensions;

namespace ProySistemaVenta.Controllers
{
    public class VentaController : Controller
    {
        // GET: Listado
        public async Task<IActionResult> Listado(string dni, string cliente, string tipoDocumento, string metodoPago, string estado, int? page)
        {
            List<Venta> lista = new List<Venta>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Venta");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        lista = JsonConvert.DeserializeObject<List<Venta>>(data) ?? new List<Venta>();
                    }
                    else
                    {
                        TempData["error"] = "No se pudo obtener el listado de ventas.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            if (!string.IsNullOrWhiteSpace(dni))
                lista = lista.Where(x => x.Cliente.Dni.Contains(dni)).ToList();

            if (!string.IsNullOrWhiteSpace(cliente))
                lista = lista.Where(x => (x.Cliente.Nombres + " " + x.Cliente.Apellidos).ToUpper().Contains(cliente.ToUpper())).ToList();

            if (!string.IsNullOrWhiteSpace(tipoDocumento))
                lista = lista.Where(x => x.Serie != null && x.Serie.StartsWith(tipoDocumento)).ToList();

            if (!string.IsNullOrWhiteSpace(metodoPago))
                lista = lista.Where(x => x.Pago != null && x.Pago.MetodoPago == metodoPago).ToList();

            if (!string.IsNullOrWhiteSpace(estado))
                lista = lista.Where(x => x.Estado == estado).ToList();

            ViewBag.Dni = dni;
            ViewBag.Cliente = cliente;
            ViewBag.TipoDocumento = tipoDocumento;
            ViewBag.MetodoPago = metodoPago;
            ViewBag.Estado = estado;

            return View(lista.ToPagedList(page ?? 1, 7));
        }

        // GET: Detalle
        public async Task<IActionResult> Detalle(int id)
        {
            Venta? venta = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Venta/{id}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        venta = JsonConvert.DeserializeObject<Venta>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
                return RedirectToAction("Listado");
            }

            if (venta == null)
                return RedirectToAction("Listado");

            return View(venta);
        }

        // GET: Nuevo
        public async Task<IActionResult> Nuevo()
        {
            ViewBag.FechaActual = DateTime.Now;
            ViewBag.Productos = new List<Producto>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Producto");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        ViewBag.Productos = JsonConvert.DeserializeObject<List<Producto>>(data) ?? new List<Producto>();
                    }
                    else
                    {
                        TempData["error"] = "No se pudo cargar la lista de productos.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            ViewBag.IdAsesor = HttpContext.Session.GetInt32("IdAsesor");
            ViewBag.Asesor = HttpContext.Session.GetString("Nombre");

            return View();
        }

        // GET: BuscarCliente
        [HttpGet]
        public async Task<IActionResult> BuscarCliente(string dni)
        {
            Cliente? cliente = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Cliente/Buscar/{dni}");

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

            ViewBag.Cliente = cliente;
            ViewBag.Productos = new List<Producto>();

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync("https://localhost:7230/api/Producto");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        ViewBag.Productos = JsonConvert.DeserializeObject<List<Producto>>(data) ?? new List<Producto>();
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            ViewBag.FechaActual = DateTime.Now;
            ViewBag.Asesor = HttpContext.Session.GetString("Nombre");
            ViewBag.IdAsesor = HttpContext.Session.GetInt32("IdAsesor");

            return View("Nuevo");
        }

        // GET: SiguienteNumero
        [HttpGet]
        public async Task<IActionResult> SiguienteNumero(string serie)
        {
            string numero = "00000001";

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Venta/SiguienteNumero/{serie}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        numero = data.Trim('"');
                    }
                }
            }
            catch
            {

            }

            return Content(numero);
        }

        // POST: Grabar
        [HttpPost]
        public async Task<IActionResult> Grabar(Venta venta, Pago pago, List<DetalleVenta> detalles)
        {
            try
            {
                venta.IdAsesor = HttpContext.Session.GetInt32("IdAsesor") ?? 0;

                NormalizarPago(pago);

                var body = new
                {
                    Venta = venta,
                    Pago = pago,
                    Detalles = detalles
                };

                using (HttpClient httpClient = new HttpClient())
                {
                    StringContent contenido = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    var rpta = await httpClient.PostAsync("https://localhost:7230/api/Venta", contenido);

                    string resultado = await rpta.Content.ReadAsStringAsync();

                    if (rpta.IsSuccessStatusCode)
                    {
                        TempData["mensaje"] = "Venta registrada correctamente.";
                    }
                    else
                    {
                        TempData["error"] = resultado;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            return RedirectToAction("Nuevo");
        }

        // POST: AnularVenta
        [HttpPost]
        public async Task<IActionResult> AnularVenta(int idVenta, string usuario, string clave)
        {
            try
            {
                var body = new { Usuario = usuario, Clave = clave };

                using (HttpClient httpClient = new HttpClient())
                {
                    StringContent contenido = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    var rpta = await httpClient.PutAsync($"https://localhost:7230/api/Venta/Anular/{idVenta}", contenido);

                    string resultado = await rpta.Content.ReadAsStringAsync();

                    if (rpta.IsSuccessStatusCode)
                    {
                        TempData["mensaje"] = "Venta anulada correctamente.";
                    }
                    else
                    {
                        TempData["error"] = resultado;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
            }

            return RedirectToAction("Listado");
        }

        private void NormalizarPago(Pago pago)
        {
            pago.Banco = pago.MetodoPago switch
            {
                "TARJETA" => pago.BancoTarjeta,
                "TRANSFERENCIA" => pago.BancoTransferencia,
                _ => null
            };

            pago.NumeroOperacion = pago.MetodoPago switch
            {
                "BILLETERA" => pago.NumeroOperacionBilletera,
                "TRANSFERENCIA" => pago.NumeroOperacionTransferencia,
                _ => null
            };

            if (pago.MetodoPago != "TARJETA")
            {
                pago.TipoTarjeta = null;
            }
            else if (pago.TipoTarjeta == "DEBITO")
            {
                pago.NumeroCuotas = 1;
            }

            if (pago.MetodoPago != "BILLETERA")
                pago.TipoBilletera = null;

            if (pago.MetodoPago != "CREDITO_HIRAOKA")
            {
                pago.CuotaInicial = null;
                pago.MontoCuota = null;
                pago.PlazoMeses = null;
            }

            if (pago.MetodoPago == "CREDITO_HIRAOKA")
                pago.NumeroCuotas = pago.PlazoMeses;
            else if (pago.MetodoPago != "TARJETA")
                pago.NumeroCuotas = null;
        }

        public async Task<IActionResult> Pdf(int id)
        {
            Venta? venta = null;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    var rpta = await httpClient.GetAsync($"https://localhost:7230/api/Venta/{id}");

                    if (rpta.IsSuccessStatusCode)
                    {
                        string data = await rpta.Content.ReadAsStringAsync();
                        venta = JsonConvert.DeserializeObject<Venta>(data);
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Error de conexión con el servidor: " + ex.Message;
                return RedirectToAction("Listado");
            }

            if (venta == null)
                return RedirectToAction("Listado");

            List<DetalleVenta> detalles = venta.Detalles.ToList();

            string nombreArchivo = venta.Serie + "-" + venta.NumeroDocumento + ".pdf";

            MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4, 30, 30, 25, 25);

            PdfWriter.GetInstance(document, ms);

            document.Open();

            Font titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);

            Font subtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);

            Font normal = FontFactory.GetFont(FontFactory.COURIER, 10);

            Font negrita = FontFactory.GetFont(FontFactory.COURIER_BOLD, 10);

            Paragraph empresa = new Paragraph("HIRAOKA S.A.C.", titulo);

            empresa.Alignment = Element.ALIGN_CENTER;

            document.Add(empresa);

            Paragraph ruc = new Paragraph("RUC : 20100016681", normal);

            ruc.Alignment = Element.ALIGN_CENTER;
            document.Add(ruc);

            Paragraph direccion = new Paragraph("Av. Abancay 594 - Lima", normal);

            direccion.Alignment = Element.ALIGN_CENTER;

            document.Add(direccion);

            Paragraph telefono = new Paragraph("Telefono : (01) 311-9000", normal);

            telefono.Alignment = Element.ALIGN_CENTER;

            document.Add(telefono);

            document.Add(new Paragraph(" "));

            Paragraph comprobante = new Paragraph(venta.TipoDocumento!.ToUpper() + " ELECTRONICA", subtitulo);

            comprobante.Alignment = Element.ALIGN_CENTER;

            document.Add(comprobante);

            Paragraph numero = new Paragraph(venta.Serie + "-" + venta.NumeroDocumento, negrita);

            numero.Alignment = Element.ALIGN_CENTER;

            document.Add(numero);

            document.Add(new Paragraph("--------------------------------------------------------------", normal));

            document.Add(new Paragraph("CLIENTE", negrita));

            document.Add(new Paragraph("--------------------------------------------------------------", normal));

            document.Add(new Paragraph("DNI        : " + venta.Cliente.Dni, normal));

            document.Add(new Paragraph("Cliente    : " + venta.Cliente.Nombres + " " + venta.Cliente.Apellidos, normal));

            document.Add(new Paragraph("Telefono   : " + venta.Cliente.Telefono, normal));

            document.Add(new Paragraph("Direccion  : " + venta.Cliente.Direccion, normal));

            document.Add(new Paragraph(" "));

            document.Add(new Paragraph("DATOS DE LA VENTA", negrita));

            document.Add(new Paragraph("--------------------------------------------------------------", normal));

            document.Add(new Paragraph("Fecha Venta      : " + venta.FechaVenta.ToString("dd/MM/yyyy"), normal));

            document.Add(new Paragraph("Fecha Emision    : " + venta.FechaEmision?.ToString("dd/MM/yyyy"), normal));

            document.Add(new Paragraph("Fecha Vencimiento: " + venta.FechaVencimiento?.ToString("dd/MM/yyyy"), normal));

            document.Add(new Paragraph("Tipo Entrega     : " + venta.TipoEntrega, normal));

            document.Add(new Paragraph("Asesor           : " + venta.Asesor.Nombres + " " + venta.Asesor.Apellidos, normal));

            document.Add(new Paragraph("Metodo de Pago : " + venta.Pago!.MetodoPago, normal));

            if (venta.Pago.MetodoPago == "TARJETA")
            {
                document.Add(new Paragraph("Tipo Tarjeta : " + venta.Pago.TipoTarjeta, normal));

                document.Add(new Paragraph("Banco : " + venta.Pago.Banco, normal));

                document.Add(new Paragraph("Cuotas : " + venta.Pago.NumeroCuotas, normal));
            }

            if (venta.Pago.MetodoPago == "TRANSFERENCIA")
            {
                document.Add(new Paragraph("Banco : " + venta.Pago.Banco, normal));

                document.Add(new Paragraph("Operacion : " + venta.Pago.NumeroOperacion, normal));
            }

            if (venta.Pago.MetodoPago == "BILLETERA")
            {
                document.Add(new Paragraph("Billetera : " + venta.Pago.TipoBilletera, normal));

                document.Add(new Paragraph("Operacion : " + venta.Pago.NumeroOperacion, normal));
            }

            if (venta.Pago.MetodoPago == "CREDITO_HIRAOKA")
            {
                document.Add(new Paragraph("Cuota Inicial : S/ " + venta.Pago.CuotaInicial?.ToString("0.00"), normal));

                document.Add(new Paragraph("Saldo Financiado : S/ " + (venta.Total - (venta.Pago.CuotaInicial ?? 0)).ToString("0.00"), normal));

                document.Add(new Paragraph("Plazo : " + venta.Pago.PlazoMeses + " meses", normal));

                document.Add(new Paragraph("Monto por Cuota : S/ " + venta.Pago.MontoCuota?.ToString("0.00"), normal));
            }

            document.Add(new Paragraph(" "));

            if (venta.TipoEntrega == "Delivery")
            {
                document.Add(new Paragraph("DATOS DE ENTREGA", negrita));

                document.Add(new Paragraph("--------------------------------------------------------------", normal));

                document.Add(new Paragraph("Direccion : " + venta.DireccionEntrega, normal));

                document.Add(new Paragraph("Referencia : " + venta.ReferenciaEntrega, normal));

                document.Add(new Paragraph("Telefono Contacto : " + venta.TelefonoEntrega, normal));

                document.Add(new Paragraph(" "));
            }

            document.Add(new Paragraph("PRODUCTOS", negrita));

            document.Add(new Paragraph("--------------------------------------------------------------", normal));

            int item = 1;

            foreach (DetalleVenta d in detalles)
            {
                document.Add(new Paragraph(item + ". " + d.Producto.Nombre, negrita));

                document.Add(new Paragraph("Garantía Fabrica : " + d.Producto.GarantiaMeses + " meses", normal));

                document.Add(new Paragraph("Garantía Extendida : " + d.GarantiaExtendidaMeses + " meses", normal));

                document.Add(new Paragraph("Costo Garantía : S/ " + d.CostoGarantia.ToString("0.00"), normal));

                document.Add(new Paragraph("Cantidad : " + d.Cantidad, normal));

                document.Add(new Paragraph("Precio : S/ " + d.PrecioUnitario.ToString("0.00"), normal));

                document.Add(new Paragraph("Subtotal : S/ " + d.Subtotal.ToString("0.00"), normal));

                document.Add(new Paragraph("--------------------------------------------------------------", normal));

                item++;
            }

            document.Add(new Paragraph(" "));

            document.Add(new Paragraph("==============================================", normal));

            document.Add(new Paragraph("Subtotal : S/ " + venta.Subtotal.ToString("0.00"), negrita));

            document.Add(new Paragraph("IGV (18%) : S/ " + venta.Igv.ToString("0.00"), negrita));

            Font total = FontFactory.GetFont(FontFactory.COURIER_BOLD, 12);

            document.Add(new Paragraph("TOTAL : S/ " + venta.Total.ToString("0.00"), total));

            document.Add(new Paragraph("==============================================", normal));

            document.Add(new Paragraph(" "));

            if (!string.IsNullOrWhiteSpace(venta.Observaciones))
            {
                document.Add(new Paragraph("OBSERVACIONES", negrita));

                document.Add(new Paragraph(venta.Observaciones, normal));

                document.Add(new Paragraph(" "));
            }

            document.Add(new Paragraph("Representación impresa del comprobante electrónico.", normal));

            document.Add(new Paragraph("Consulte su validez en:", normal));

            document.Add(new Paragraph("https://e-consulta.sunat.gob.pe", negrita));

            document.Add(new Paragraph(" "));

            Paragraph gracias = new Paragraph("¡GRACIAS POR SU COMPRA!", subtitulo);

            gracias.Alignment = Element.ALIGN_CENTER;

            document.Add(gracias);

            document.Add(new Paragraph(" "));

            Paragraph mensaje = new Paragraph("Conserve este comprobante para cualquier cambio o garantía.", normal);

            mensaje.Alignment = Element.ALIGN_CENTER;

            document.Add(mensaje);

            document.Add(new Paragraph(" "));

            Paragraph asesor = new Paragraph("Asesor : " + venta.Asesor.Nombres + " " + venta.Asesor.Apellidos, normal);

            asesor.Alignment = Element.ALIGN_CENTER;

            document.Add(asesor);

            document.Add(new Paragraph(" "));

            Paragraph empresaFinal = new Paragraph("HIRAOKA S.A.C.", subtitulo);

            empresaFinal.Alignment = Element.ALIGN_CENTER;

            document.Add(empresaFinal);

            document.Close();

            return File(ms.ToArray(), "application/pdf", $"{venta.Serie}-{venta.NumeroDocumento}.pdf");
        }

    }

}