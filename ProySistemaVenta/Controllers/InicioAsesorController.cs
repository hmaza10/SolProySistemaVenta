using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProySistemaVenta.Models;
using System.Data;

namespace ProySistemaVenta.Controllers
{
    public class InicioAsesorController : Controller
    {
        // Cadena de conexión
        private readonly IConfiguration _config;
        private readonly string cad_cnx;

        public InicioAsesorController(IConfiguration config)
        {
            _config = config;
            cad_cnx = _config.GetConnectionString("CadenaSQL")!;
        }

        private DashboardInicio DashboardInicio()
        {
            DashboardInicio dashboard = new DashboardInicio();

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand("sp_dashboard_inicio", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    dashboard.VentasHoy = Convert.ToInt32(dr["VentasHoy"]);
                    dashboard.IngresosHoy = Convert.ToDecimal(dr["IngresosHoy"]);
                    dashboard.GarantiasHoy = Convert.ToInt32(dr["GarantiasHoy"]);
                    dashboard.TotalVentas = Convert.ToInt32(dr["TotalVentas"]);
                    dashboard.TotalGarantias = Convert.ToInt32(dr["TotalGarantias"]);
                }
                if (dr.NextResult())
                {
                    while (dr.Read())
                    {
                        dashboard.UltimasVentas.Add(new Venta()
                        {
                            Serie = dr["serie"].ToString(),
                            NumeroDocumento = dr["numero_documento"].ToString(),
                            Total = Convert.ToDecimal(dr["total"])
                        });
                    }
                }

                if (dr.NextResult())
                {
                    while (dr.Read())
                    {
                        dashboard.UltimasGarantias.Add(new Garantia()
                        {
                            Codigo = dr["codigo"].ToString(),
                            Estado = dr["estado"].ToString()
                        });
                    }
                }
                dr.Close();
            }
            return dashboard;
        }

        public IActionResult InicioAsesor()
        {
            DashboardInicio dashboard = DashboardInicio();

            return View(dashboard);
        }
    }
}
