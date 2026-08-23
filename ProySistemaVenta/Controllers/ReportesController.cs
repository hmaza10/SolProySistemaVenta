using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProySistemaVenta.Models;
using System.Data;
using System.Linq;
using X.PagedList;
using X.PagedList.Extensions;

using ClosedXML.Excel;

namespace ProySistemaVenta.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IConfiguration _config;
        private readonly string cad_cnx;

        public ReportesController(IConfiguration config)
        {
            _config = config;
            cad_cnx = _config.GetConnectionString("CadenaSQL")!;
        }

        private List<Venta> ListarReporteVentas(DateTime? inicio, DateTime? fin)
        {
            List<Venta> lista = new List<Venta>();

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_reporte_ventas", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@inicio",
                    inicio.HasValue ? inicio.Value.Date : DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@fin",
                    fin.HasValue ? fin.Value.Date : DBNull.Value
                );

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Venta venta = new Venta();

                    venta.IdVenta = Convert.ToInt32(dr["id_venta"]);
                    venta.FechaVenta = Convert.ToDateTime(dr["fecha_venta"]);
                    venta.Subtotal = Convert.ToDecimal(dr["subtotal"]);
                    venta.Igv = Convert.ToDecimal(dr["igv"]);
                    venta.Total = Convert.ToDecimal(dr["total"]);
                    venta.TipoDocumento = dr["tipo_documento"].ToString();
                    venta.Serie = dr["serie"].ToString();
                    venta.NumeroDocumento = dr["numero_documento"].ToString();
                    venta.Estado = dr["estado"].ToString();

                    venta.Cliente = new Cliente()
                    {
                        IdCliente = Convert.ToInt32(dr["id_cliente"]),
                        Dni = dr["dni"].ToString(),
                        Nombres = dr["nombres"].ToString(),
                        Apellidos = dr["apellidos"].ToString()
                    };

                    venta.Asesor = new AsesorVentas()
                    {
                        IdAsesor = Convert.ToInt32(dr["id_asesor"]),
                        Nombres = dr["asesor_nombres"].ToString(),
                        Apellidos = dr["asesor_apellidos"].ToString()
                    };

                    venta.Pago = new Pago()
                    {
                        MetodoPago = dr["metodo_pago"]?.ToString()
                    };

                    lista.Add(venta);
                }

                dr.Close();
            }

            return lista;
        }


        private int TotalVentasPeriodo(DateTime? inicio, DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_total_ventas_periodo",
                    cn
                );

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@inicio",
                    inicio.HasValue ? inicio.Value.Date : DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@fin",
                    fin.HasValue ? fin.Value.Date : DBNull.Value
                );

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        private decimal MontoVentasPeriodo(DateTime? inicio, DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_monto_ventas_periodo",
                    cn
                );

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@inicio",
                    inicio.HasValue ? inicio.Value.Date : DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@fin",
                    fin.HasValue ? fin.Value.Date : DBNull.Value
                );

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private decimal PromedioVentasPeriodo(DateTime? inicio, DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_promedio_ventas_periodo",
                    cn
                );

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@inicio",
                    inicio.HasValue ? inicio.Value.Date : DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@fin",
                    fin.HasValue ? fin.Value.Date : DBNull.Value
                );

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        private int VentasCredito(DateTime? inicio, DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(
                    "sp_ventas_credito",
                    cn
                );

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@inicio",
                    inicio.HasValue ? inicio.Value.Date : DBNull.Value
                );

                cmd.Parameters.AddWithValue(
                    "@fin",
                    fin.HasValue ? fin.Value.Date : DBNull.Value
                );

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private List<Garantia> ListarReporteGarantias(DateTime? inicio, DateTime? fin, string garantiaExtendida)
        {
            List<Garantia> lista = new List<Garantia>();

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_reporte_garantias",cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio", inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin",fin.HasValue ? fin.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@garantiaExtendida", string.IsNullOrEmpty(garantiaExtendida)? DBNull.Value: garantiaExtendida);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Garantia garantia = new Garantia();

                    garantia.IdGarantia = Convert.ToInt32(dr["id_garantia"]);

                    garantia.Codigo = dr["codigo"].ToString();

                    garantia.FechaSolicitud = Convert.ToDateTime(dr["fecha_solicitud"]);

                    garantia.FechaVencimiento = Convert.ToDateTime(dr["fecha_vencimiento"]);

                    garantia.Estado = dr["estado"].ToString();

                    garantia.DetalleVenta = new DetalleVenta()
                    {
                        GarantiaExtendidaMeses =Convert.ToInt32(dr["garantia_extendida_meses"]),
                        Producto = new Producto()
                        {
                            IdProducto =Convert.ToInt32(dr["id_producto"]),
                            Nombre =dr["nombre_producto"].ToString(),
                            GarantiaMeses = Convert.ToInt32(dr["garantia_meses"])
                        },

                        Venta = new Venta()
                        {
                            IdVenta = Convert.ToInt32(dr["id_venta"]),

                            Cliente = new Cliente()
                            {
                                IdCliente = Convert.ToInt32(dr["id_cliente"]),
                                Nombres = dr["nombres"].ToString(),
                                Apellidos = dr["apellidos"].ToString()
                            }
                        }
                    };

                    lista.Add(garantia);
                }
                dr.Close();
            }
            return lista;
        }

        private int TotalGarantias(DateTime? inicio, DateTime? fin, string garantiaExtendida)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_total_garantias",cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio",inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin",fin.HasValue ? fin.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@garantiaExtendida", string.IsNullOrEmpty(garantiaExtendida)? DBNull.Value: garantiaExtendida);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int TotalGarantiasVigentes(DateTime? inicio,DateTime? fin,string garantiaExtendida)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_total_garantias_vigentes", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio",inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin", fin.HasValue ? fin.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@garantiaExtendida", string.IsNullOrEmpty(garantiaExtendida)? DBNull.Value: garantiaExtendida);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int TotalGarantiasVencidas(DateTime? inicio,DateTime? fin,string garantiaExtendida)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_total_garantias_vencidas",cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio",inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin", fin.HasValue ? fin.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@garantiaExtendida",string.IsNullOrEmpty(garantiaExtendida)? DBNull.Value: garantiaExtendida);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int TotalGarantiasExtendidas(DateTime? inicio,DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_total_garantias_extendidas",cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio",inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin",fin.HasValue ? fin.Value.Date : DBNull.Value);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private decimal PromedioGarantia(DateTime? inicio,DateTime? fin)
        {
            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_promedio_garantia", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@inicio", inicio.HasValue ? inicio.Value.Date : DBNull.Value);

                cmd.Parameters.AddWithValue("@fin", fin.HasValue ? fin.Value.Date : DBNull.Value);

                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }



        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Ventas(DateTime? inicio, DateTime? fin, int? page)
        {
            var lista = ListarReporteVentas(inicio, fin);

            int totalVentas = TotalVentasPeriodo(inicio, fin);
            decimal montoVentas = MontoVentasPeriodo(inicio, fin);
            decimal promedioVentas = PromedioVentasPeriodo(inicio, fin);
            int ventasCredito = VentasCredito(inicio, fin);

            ViewBag.Inicio = inicio?.ToString("yyyy-MM-dd");
            ViewBag.Fin = fin?.ToString("yyyy-MM-dd");

            ViewBag.TotalVentas = totalVentas;
            ViewBag.MontoVentas = montoVentas;
            ViewBag.PromedioVentas = promedioVentas;
            ViewBag.VentasCredito = ventasCredito;

            int pagina = page ?? 1;

            return View(lista.ToPagedList(pagina, 7));
        }

        public IActionResult ExportarPDF(DateTime? inicio, DateTime? fin)
        {
            List<Venta> ventas = ListarReporteVentas(inicio, fin);

            long totalVentas = TotalVentasPeriodo(inicio, fin);

            decimal montoVentas = MontoVentasPeriodo(inicio, fin);

            decimal ticketPromedio = PromedioVentasPeriodo(inicio, fin);

            long ventasCredito = VentasCredito(inicio, fin);

            using (MemoryStream stream = new MemoryStream())
            {
                Document documento = new Document(PageSize.A4.Rotate());

                PdfWriter.GetInstance(documento, stream);

                documento.Open();

                Font titulo = FontFactory.GetFont(FontFactory.HELVETICA,20,Font.BOLD);

                Font subtitulo = FontFactory.GetFont(FontFactory.HELVETICA,11,Font.NORMAL);

                Font negrita = FontFactory.GetFont(FontFactory.HELVETICA,11,Font.BOLD);

                Paragraph p1 = new Paragraph("HIRAOKA", titulo);
                p1.Alignment = Element.ALIGN_CENTER;

                documento.Add(p1);

                documento.Add(new Paragraph(" "));

                Paragraph p2 = new Paragraph("REPORTE GENERAL DE VENTAS",negrita);

                p2.Alignment = Element.ALIGN_CENTER;

                documento.Add(p2);

                documento.Add(new Paragraph(" "));

                documento.Add( new Paragraph("Fecha de generación : " + DateTime.Now.ToString("dd/MM/yyyy")));

                documento.Add(new Paragraph("Desde : " + (inicio.HasValue? inicio.Value.ToString("dd/MM/yyyy"): "TODAS")));

                documento.Add(new Paragraph("Hasta : " + (fin.HasValue? fin.Value.ToString("dd/MM/yyyy"): "TODAS")));

                documento.Add(new Paragraph(" "));

                PdfPTable resumen = new PdfPTable(4);

                resumen.WidthPercentage = 100;

                resumen.SpacingBefore = 10;

                resumen.SpacingAfter = 20;

                resumen.SetWidths(new float[] { 2, 2, 2, 2 });

                PdfPCell c1 = new PdfPCell(new Phrase("Total Ventas\n" + totalVentas));

                c1.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell c2 = new PdfPCell(new Phrase("Monto Vendido\nS/ " + montoVentas.ToString("N2")));

                c2.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell c3 = new PdfPCell(new Phrase("Ticket Promedio\nS/ " + ticketPromedio.ToString("N2")));

                c3.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell c4 = new PdfPCell(new Phrase("Ventas Crédito\n" + ventasCredito));

                c4.HorizontalAlignment = Element.ALIGN_CENTER;

                resumen.AddCell(c1);
                resumen.AddCell(c2);
                resumen.AddCell(c3);
                resumen.AddCell(c4);

                documento.Add(resumen);

                PdfPTable tabla = new PdfPTable(9);

                tabla.WidthPercentage = 100;

                tabla.SetWidths(
                    new float[]{0.7f,1.2f,2.6f,2.0f,2.3f,1.3f,1.0f,1.2f,1.1f});

                tabla.AddCell(Encabezado("N°"));
                tabla.AddCell(Encabezado("Fecha"));
                tabla.AddCell(Encabezado("Documento"));
                tabla.AddCell(Encabezado("Cliente"));
                tabla.AddCell(Encabezado("Asesor"));
                tabla.AddCell(Encabezado("Subtotal"));
                tabla.AddCell(Encabezado("IGV"));
                tabla.AddCell(Encabezado("Total"));
                tabla.AddCell(Encabezado("Estado"));

                int contador = 1;

                foreach (Venta v in ventas)
                {
                    tabla.AddCell(contador.ToString());

                    tabla.AddCell(v.FechaVenta.ToString("dd/MM/yyyy"));

                    tabla.AddCell( v.TipoDocumento + " - " + v.Serie + " - " + v.NumeroDocumento);

                    tabla.AddCell(v.Cliente.Nombres + " - " + v.Cliente.Apellidos);

                    tabla.AddCell(v.Asesor.Nombres + " " + v.Asesor.Apellidos);

                    tabla.AddCell("S/ " + v.Subtotal.ToString("N2"));

                    tabla.AddCell("S/ " + v.Igv.ToString("N2"));

                    tabla.AddCell("S/ " + v.Total.ToString("N2"));

                    tabla.AddCell(v.Estado);

                    contador++;
                }

                documento.Add(tabla);

                documento.Close();

                return File(stream.ToArray(),"application/pdf","ReporteVentas.pdf");
            }
        }

        public IActionResult ExportarExcel(DateTime? inicio, DateTime? fin)
        {
            List<Venta> ventas = ListarReporteVentas(inicio, fin);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte Ventas");

                worksheet.Cell(1, 1).Value = "HIRAOKA";
                worksheet.Range(1, 1, 1, 9).Merge();

                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                worksheet.Cell(2, 1).Value = "REPORTE GENERAL DE VENTAS";
                worksheet.Range(2, 1, 2, 9).Merge();

                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Font.FontSize = 13;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                worksheet.Cell(4, 1).Value = "Fecha de generación:";

                worksheet.Cell(4, 2).Value = DateTime.Now.ToString("dd/MM/yyyy");

                worksheet.Cell(5, 1).Value = "Desde:";

                worksheet.Cell(5, 2).Value = inicio.HasValue ? inicio.Value.ToString("dd/MM/yyyy"): "TODAS";

                worksheet.Cell(6, 1).Value = "Hasta:";

                worksheet.Cell(6, 2).Value = fin.HasValue? fin.Value.ToString("dd/MM/yyyy"): "TODAS";

                int totalVentas = TotalVentasPeriodo(inicio, fin);

                decimal montoVentas = MontoVentasPeriodo(inicio, fin);

                decimal ticketPromedio = PromedioVentasPeriodo(inicio, fin);

                int ventasCredito = VentasCredito(inicio, fin);

                worksheet.Cell(8, 1).Value = "Total Ventas";
                worksheet.Cell(8, 2).Value = totalVentas;

                worksheet.Cell(8, 4).Value = "Monto Vendido";
                worksheet.Cell(8, 5).Value = montoVentas;

                worksheet.Cell(8, 7).Value = "Ticket Promedio";
                worksheet.Cell(8, 8).Value = ticketPromedio;


                worksheet.Cell(9, 1).Value = "Ventas Crédito";
                worksheet.Cell(9, 2).Value = ventasCredito;

                int filaCabecera = 11;

                worksheet.Cell(filaCabecera, 1).Value = "N°";
                worksheet.Cell(filaCabecera, 2).Value = "Fecha";
                worksheet.Cell(filaCabecera, 3).Value = "Documento";
                worksheet.Cell(filaCabecera, 4).Value = "Cliente";
                worksheet.Cell(filaCabecera, 5).Value = "Asesor";
                worksheet.Cell(filaCabecera, 6).Value = "Subtotal";
                worksheet.Cell(filaCabecera, 7).Value = "IGV";
                worksheet.Cell(filaCabecera, 8).Value = "Total";
                worksheet.Cell(filaCabecera, 9).Value = "Estado";

                var encabezado = worksheet.Range(filaCabecera, 1, filaCabecera, 9);

                encabezado.Style.Font.Bold = true;

                encabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                encabezado.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                int fila = 12;
                int contador = 1;

                foreach (Venta v in ventas)
                {
                    worksheet.Cell(fila, 1).Value = contador;

                    worksheet.Cell(fila, 2).Value = v.FechaVenta.ToString("dd/MM/yyyy");

                    worksheet.Cell(fila, 3).Value = v.TipoDocumento + " - " + v.Serie + " - " + v.NumeroDocumento;

                    worksheet.Cell(fila, 4).Value = v.Cliente.Nombres + " " + v.Cliente.Apellidos;

                    worksheet.Cell(fila, 5).Value = v.Asesor.Nombres + " " + v.Asesor.Apellidos;

                    worksheet.Cell(fila, 6).Value = v.Subtotal;

                    worksheet.Cell(fila, 7).Value = v.Igv;

                    worksheet.Cell(fila, 8).Value = v.Total;

                    worksheet.Cell(fila, 9).Value = v.Estado;

                    fila++;
                    contador++;
                }

                if (ventas.Count > 0)
                {
                    worksheet.Range(12, 6, fila - 1, 8).Style.NumberFormat.Format = "\"S/ \"#,##0.00";
                }

                worksheet.Cell(8, 5).Style.NumberFormat.Format = "\"S/ \"#,##0.00";

                worksheet.Cell(8, 8).Style.NumberFormat.Format = "\"S/ \"#,##0.00";


                if (ventas.Count > 0)
                {
                    var tabla = worksheet.Range(11, 1, fila - 1, 9);

                    tabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    tabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","ReporteVentas.xlsx");
                }
            }
        }

        private PdfPCell Encabezado(string texto)
        {
            PdfPCell cell = new PdfPCell(new Phrase(texto));

            cell.BackgroundColor = new BaseColor(215, 25, 32);

            cell.HorizontalAlignment = Element.ALIGN_CENTER;

            cell.VerticalAlignment = Element.ALIGN_MIDDLE;

            cell.Padding = 6;

            return cell;
        }

        public IActionResult Garantias(DateTime? inicio, DateTime? fin, string garantiaExtendida = "", int? page = null)
        {
            var lista = ListarReporteGarantias(inicio,fin,garantiaExtendida);

            int totalGarantias = TotalGarantias(inicio,fin,garantiaExtendida);

            int garantiasVigentes = TotalGarantiasVigentes(inicio,fin,garantiaExtendida);

            int garantiasVencidas = TotalGarantiasVencidas(inicio,fin,garantiaExtendida);

            int garantiasExtendidas = TotalGarantiasExtendidas(inicio,fin);

            decimal promedioGarantia = PromedioGarantia(inicio,fin);

            ViewBag.Inicio = inicio?.ToString("yyyy-MM-dd");

            ViewBag.Fin = fin?.ToString("yyyy-MM-dd");

            ViewBag.GarantiaExtendida = garantiaExtendida;

            ViewBag.TotalGarantias = totalGarantias;

            ViewBag.GarantiasVigentes = garantiasVigentes;

            ViewBag.GarantiasVencidas = garantiasVencidas;

            ViewBag.GarantiasExtendidas = garantiasExtendidas;

            ViewBag.PromedioGarantia = promedioGarantia;

            int pagina = page ?? 1;

            return View(lista.ToPagedList(pagina, 7));
        }
        
        public IActionResult ExportarPDFGarantias(DateTime? inicio, DateTime? fin,string garantiaExtendida = "")
        {
            List<Garantia> garantias = ListarReporteGarantias(inicio, fin, garantiaExtendida);

            int totalGarantias = TotalGarantias(inicio, fin, garantiaExtendida);

            int conExtendida = TotalGarantiasExtendidas(inicio, fin);

            decimal promedio = PromedioGarantia(inicio, fin);

            using (MemoryStream stream = new MemoryStream())
            {
                Document documento = new Document(PageSize.A4.Rotate());

                PdfWriter.GetInstance(documento, stream);

                documento.Open();

                Font titulo = FontFactory.GetFont(FontFactory.HELVETICA,20,Font.BOLD);

                Font negrita = FontFactory.GetFont(FontFactory.HELVETICA,11,Font.BOLD);

                Paragraph p1 = new Paragraph("HIRAOKA", titulo);

                p1.Alignment = Element.ALIGN_CENTER;

                documento.Add(p1);

                documento.Add(new Paragraph(" "));

                Paragraph p2 = new Paragraph("REPORTE GENERAL DE GARANTÍAS",negrita);

                p2.Alignment = Element.ALIGN_CENTER;

                documento.Add(p2);

                documento.Add(new Paragraph(" "));

                documento.Add(new Paragraph("Fecha de generación : " + DateTime.Now.ToString("dd/MM/yyyy")));

                documento.Add(new Paragraph("Desde : " + (inicio.HasValue? inicio.Value.ToString("dd/MM/yyyy"): "TODAS")));

                documento.Add(new Paragraph("Hasta : " + (fin.HasValue? fin.Value.ToString("dd/MM/yyyy"): "TODAS")));

                documento.Add(new Paragraph("Garantía Extendida : " + (string.IsNullOrEmpty(garantiaExtendida)? "TODAS": garantiaExtendida)));

                documento.Add(new Paragraph(" "));

                PdfPTable resumen = new PdfPTable(3);

                resumen.WidthPercentage = 100;

                resumen.SpacingBefore = 10;

                resumen.SpacingAfter = 20;

                resumen.SetWidths(new float[] { 2, 2, 2 });

                PdfPCell c1 = new PdfPCell(new Phrase("Total Garantías\n" + totalGarantias));

                c1.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell c2 = new PdfPCell(new Phrase("Con Garantía Ext.\n" + conExtendida));

                c2.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell c3 = new PdfPCell(new Phrase("Promedio\n" + promedio.ToString("N2") + " meses"));

                c3.HorizontalAlignment = Element.ALIGN_CENTER;

                resumen.AddCell(c1);
                resumen.AddCell(c2);
                resumen.AddCell(c3);

                documento.Add(resumen);

                PdfPTable tabla = new PdfPTable(10);

                tabla.WidthPercentage = 100;

                tabla.SetWidths(new float[]{0.7f,1.5f,1.3f,2.2f,2.6f,1.2f,1.2f,1.2f,0.8f,1.2f});

                tabla.AddCell(Encabezado("N°"));
                tabla.AddCell(Encabezado("Código"));
                tabla.AddCell(Encabezado("Fecha"));
                tabla.AddCell(Encabezado("Cliente"));
                tabla.AddCell(Encabezado("Producto"));
                tabla.AddCell(Encabezado("Base"));
                tabla.AddCell(Encabezado("Ext."));
                tabla.AddCell(Encabezado("Total"));
                tabla.AddCell(Encabezado("Vence"));
                tabla.AddCell(Encabezado("Estado"));

                int contador = 1;

                foreach (Garantia g in garantias)
                {
                    tabla.AddCell(contador.ToString());

                    tabla.AddCell(g.Codigo);

                    tabla.AddCell(g.FechaSolicitud.ToString("dd/MM/yyyy"));

                    tabla.AddCell(g.DetalleVenta.Venta.Cliente.Nombres + " " + g.DetalleVenta.Venta.Cliente.Apellidos);

                    tabla.AddCell(g.DetalleVenta.Producto.Nombre);

                    int baseGarantia =g.DetalleVenta.Producto.GarantiaMeses;

                    int ext = g.DetalleVenta.GarantiaExtendidaMeses;

                    tabla.AddCell(baseGarantia + " meses");

                    tabla.AddCell(ext + " meses");

                    tabla.AddCell((baseGarantia + ext) + " meses");

                    tabla.AddCell(g.FechaVencimiento.ToString("dd/MM/yyyy"));

                    tabla.AddCell(g.Estado);

                    contador++;
                }

                documento.Add(tabla);

                documento.Close();

                return File(stream.ToArray(),"application/pdf","ReporteGarantias.pdf");
            }
        }
        public IActionResult ExportarExcelGarantias(DateTime? inicio, DateTime? fin, string garantiaExtendida = "")
        {
            List<Garantia> garantias = ListarReporteGarantias(inicio, fin, garantiaExtendida);

            int totalGarantias = TotalGarantias(inicio, fin, garantiaExtendida);

            int conExtendida = TotalGarantiasExtendidas(inicio, fin);

            decimal promedio = PromedioGarantia(inicio, fin);

            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet sheet = workbook.Worksheets.Add("Reporte Garantias");

                sheet.Range("A1:K1").Merge();

                sheet.Cell("A1").Value = "HIRAOKA";

                sheet.Cell("A1").Style.Font.Bold = true;
                sheet.Cell("A1").Style.Font.FontSize = 16;
                sheet.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                sheet.Range("A2:K2").Merge();

                sheet.Cell("A2").Value = "REPORTE GENERAL DE GARANTÍAS";

                sheet.Cell("A2").Style.Font.Bold = true;
                sheet.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                sheet.Cell("A4").Value = "Fecha de generación:";
                sheet.Cell("B4").Value = DateTime.Now.ToString("dd/MM/yyyy");

                sheet.Cell("A5").Value = "Desde:";
                sheet.Cell("B5").Value = inicio.HasValue ? inicio.Value.ToString("dd/MM/yyyy"): "TODAS";

                sheet.Cell("A6").Value = "Hasta:";
                sheet.Cell("B6").Value = fin.HasValue ? fin.Value.ToString("dd/MM/yyyy"): "TODAS";

                sheet.Cell("A7").Value = "Garantía Extendida:";
                sheet.Cell("B7").Value = string.IsNullOrEmpty(garantiaExtendida) ? "TODAS" : garantiaExtendida;

                sheet.Range("A4:A7").Style.Font.Bold = true;


                sheet.Cell("A9").Value = "Total Garantías";
                sheet.Cell("A10").Value = totalGarantias;

                sheet.Cell("D9").Value = "Con Garantía Extendida";

                sheet.Cell("D10").Value = conExtendida;

                sheet.Cell("F9").Value = "Promedio Garantía";

                sheet.Cell("F10").Value = promedio.ToString("N2") + " meses";

                sheet.Range("A9:A10").Style.Font.Bold = true;

                sheet.Range("D9:D10").Style.Font.Bold = true;

                sheet.Range("F9:F10").Style.Font.Bold = true;

                int filaCabecera = 12;

                sheet.Cell(filaCabecera, 1).Value = "N°";
                sheet.Cell(filaCabecera, 2).Value = "Código";
                sheet.Cell(filaCabecera, 3).Value = "Fecha Registro";
                sheet.Cell(filaCabecera, 4).Value = "Cliente";
                sheet.Cell(filaCabecera, 5).Value = "Producto";
                sheet.Cell(filaCabecera, 6).Value = "Garantía Base";
                sheet.Cell(filaCabecera, 7).Value = "Garantía Ext.";
                sheet.Cell(filaCabecera, 8).Value = "Garantía Total";
                sheet.Cell(filaCabecera, 9).Value = "Vence";
                sheet.Cell(filaCabecera, 10).Value = "Extendida";
                sheet.Cell(filaCabecera, 11).Value = "Estado";


                IXLRange cabecera = sheet.Range("A12:K12");

                cabecera.Style.Font.Bold = true;

                cabecera.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                cabecera.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                cabecera.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                cabecera.Style.Border.InsideBorder = XLBorderStyleValues.Thin;


                int fila = 13;
                int numero = 1;

                foreach (Garantia g in garantias)
                {
                    sheet.Cell(fila, 1).Value = numero++;

                    sheet.Cell(fila, 2).Value = g.Codigo;

                    sheet.Cell(fila, 3).Value = g.FechaSolicitud.ToString("dd/MM/yyyy");

                    sheet.Cell(fila, 4).Value = g.DetalleVenta.Venta.Cliente.Nombres + " " + g.DetalleVenta.Venta.Cliente.Apellidos;

                    sheet.Cell(fila, 5).Value = g.DetalleVenta.Producto.Nombre;

                    int baseGarantia = g.DetalleVenta.Producto.GarantiaMeses;

                    int ext = g.DetalleVenta.GarantiaExtendidaMeses;

                    sheet.Cell(fila, 6).Value = baseGarantia + " meses";

                    sheet.Cell(fila, 7).Value = ext + " meses";

                    sheet.Cell(fila, 8).Value = (baseGarantia + ext) + " meses";

                    sheet.Cell(fila, 9).Value = g.FechaVencimiento.ToString("dd/MM/yyyy");

                    sheet.Cell(fila, 10).Value = ext > 0 ? "Sí" : "No";

                    sheet.Cell(fila, 11).Value = g.Estado;

                    fila++;
                }

                if (fila > 13)
                {
                    IXLRange tabla = sheet.Range("A12:K" + (fila - 1));

                    tabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    tabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    tabla.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                sheet.Range("A12:C" + (fila - 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                sheet.Range("F12:K" + (fila - 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                sheet.Columns("A:K").AdjustToContents();

                sheet.Column("D").Width = 25;
                sheet.Column("E").Width = 30;


                using (MemoryStream stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);

                    return File(stream.ToArray(),"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet","ReporteGarantias.xlsx");
                }
            }
        }

    }

}