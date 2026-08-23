using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ProySistemaVenta.Models;

namespace ProySistemaVenta.Controllers
{
    public class ClienteController : Controller
    {
        private readonly IConfiguration _config;
        private readonly string cad_cnx;

        public ClienteController(IConfiguration config)
        {
            _config = config;
            cad_cnx = _config.GetConnectionString("CadenaSQL")!;
        }

        private Cliente BuscarClientePorDni(string dni)
        {
            Cliente cliente = null;

            using (SqlConnection cn = new SqlConnection(cad_cnx))
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand(@"
                    SELECT *
                    FROM TB_CLIENTE
                    WHERE dni = @dni", cn);

                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@dni", dni);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cliente = new Cliente
                    {
                        IdCliente = Convert.ToInt32(dr["id_cliente"]),
                        Dni = dr["dni"].ToString(),
                        Nombres = dr["nombres"].ToString(),
                        Apellidos = dr["apellidos"].ToString(),
                        Telefono = dr["telefono"].ToString(),
                        Correo = dr["correo"].ToString(),
                        Direccion = dr["direccion"].ToString(),
                        Estado = dr["estado"].ToString()
                    };
                }

                dr.Close();
            }

            return cliente;
        }

        [HttpGet]
        public JsonResult Buscar(string dni)
        {
            Cliente cliente = BuscarClientePorDni(dni);

            return Json(cliente);
        }
    }
}