using Microsoft.AspNetCore.Mvc;
using SWE2_Prova2_Web.Models;
using System.Text.Json;

namespace SWE2_Prova2_Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly string apiUrl = "https://localhost:7068/api/Usuarios";

        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(int id, string senha)
        {
            using var client = new HttpClient();
            var response = await client.GetAsync($"{apiUrl}/{id}");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Erro = "Usuário não encontrado.";
                return View();
            }

            string json = await response.Content.ReadAsStringAsync();

            var usuario = JsonDocument.Parse(json).RootElement;

            bool status = usuario.GetProperty("status").GetBoolean();
            string senhaApi = usuario.GetProperty("senha").GetString();
            string nome = usuario.GetProperty("nome").GetString();

            if (!status)
            {
                ViewBag.Erro = "Usuário inativo.";
                return View();
            }

            if (senhaApi != senha)
            {
                ViewBag.Erro = "Senha incorreta.";
                return View();
            }

            HttpContext.Session.SetInt32("UsuarioId", id);
            HttpContext.Session.SetString("UsuarioNome", nome);

            return RedirectToAction("Index", "Produtos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
