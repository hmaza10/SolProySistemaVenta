using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ProySistemaVenta.Controllers
{
    public class LoginController : Controller
    {
        // GET
        public IActionResult Index()
        {
            return View();
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> Ingresar(string usuario, string clave)
        {
            try
            {
                using (HttpClient cliente = new HttpClient())
                {
                    var body = new
                    {
                        usuario = usuario,
                        clave = clave
                    };

                    StringContent contenido = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    var rpta = await cliente.PostAsync("https://localhost:7230/api/Login/Ingresar", contenido);

                    if (!rpta.IsSuccessStatusCode)
                    {
                        ViewBag.Mensaje = "Usuario o contraseña incorrectos";
                        return View("Index");
                    }

                    string data = await rpta.Content.ReadAsStringAsync();

                    dynamic usu = JsonConvert.DeserializeObject(data)!;

                    HttpContext.Session.SetInt32("IdUsuario", (int)usu.idUsuario);
                    HttpContext.Session.SetString("Usuario", (string)usu.usuario);
                    HttpContext.Session.SetString("Nombre", (string)usu.nombre);
                    HttpContext.Session.SetString("Rol", (string)usu.rol);

                    if (usu.idAsesor != null)
                    {
                        HttpContext.Session.SetInt32("IdAsesor", (int)usu.idAsesor);
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error de conexión con el servidor: " + ex.Message;
                return View("Index");
            }

            return RedirectToAction("inicioAsesor", "inicioAsesor");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}