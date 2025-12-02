using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using SWE2_Prova2_Web.Models;

namespace SWE2_Prova2_Web.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly string apiUrl = "https://localhost:7068/api/Produtos";

        private int? UsuarioLogado()
        {
            return HttpContext.Session.GetInt32("UsuarioId");
        }

        private IActionResult RedirecionarSeNaoLogado()
        {
            if (UsuarioLogado() == null)
                return RedirectToAction("Index", "Login");

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            List<Produto> listaProdutos = new List<Produto>();

            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                listaProdutos = JsonSerializer.Deserialize<List<Produto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return View("~/Views/Produtos/Index.cshtml", listaProdutos);
        }

        public IActionResult GetProduto()
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetProduto(int id)
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            Produto produto = null;

            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetAsync($"{apiUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Erro = "Produto não encontrado.";
                    return View();
                }

                var json = await response.Content.ReadAsStringAsync();
                produto = JsonSerializer.Deserialize<Produto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return View(produto);
        }

        public IActionResult AddProduto()
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduto(Produto produto)
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            produto.IdUsuarioCadastro = UsuarioLogado().Value;
            produto.Status = true;

            Produto produtoCriado = null;

            using (var httpClient = new HttpClient())
            {
                var json = JsonSerializer.Serialize(produto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(apiUrl, content);

                var result = await response.Content.ReadAsStringAsync();
                produtoCriado = JsonSerializer.Deserialize<Produto>(result,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return View(produtoCriado);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateProduto(int id)
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            Produto produto = null;

            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetAsync($"{apiUrl}/{id}");
                var json = await response.Content.ReadAsStringAsync();

                produto = JsonSerializer.Deserialize<Produto>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return View(produto);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduto(Produto produto)
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            var usuarioId = UsuarioLogado().Value;

            using (var httpClient = new HttpClient())
            {
                var responseGet = await httpClient.GetAsync($"{apiUrl}/{produto.Id}");
                var jsonOriginal = await responseGet.Content.ReadAsStringAsync();

                var original = JsonSerializer.Deserialize<Produto>(jsonOriginal,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                produto.IdUsuarioCadastro = original.IdUsuarioCadastro;

                produto.IdUsuarioUpdate = usuarioId;

                var json = JsonSerializer.Serialize(produto);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PutAsync($"{apiUrl}/{produto.Id}", content);

                ViewBag.Result = response.IsSuccessStatusCode ? "Sucesso" : "Erro";
            }

            return View(produto);
        }


        [HttpPost]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            var auth = RedirecionarSeNaoLogado();
            if (auth != null) return auth;

            var usuarioId = UsuarioLogado().Value;

            using var client = new HttpClient();

            var respGet = await client.GetAsync($"{apiUrl}/{id}");
            if (!respGet.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var jsonGet = await respGet.Content.ReadAsStringAsync();
            var produto = JsonSerializer.Deserialize<Produto>(jsonGet,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            produto.Status = false;
            produto.IdUsuarioUpdate = usuarioId;

            var jsonPut = JsonSerializer.Serialize(produto);
            var content = new StringContent(jsonPut, Encoding.UTF8, "application/json");

            await client.PutAsync($"{apiUrl}/{id}", content);

            return RedirectToAction("Index");
        }

    }
}
