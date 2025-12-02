using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using SWE2_Prova2_Desktop.Models;

namespace SWE2_Prova2_Desktop.Services
{
    public class APIConnection
    {
        private readonly HttpClient _http;

        public APIConnection()
        {
            _http = new HttpClient();
            _http.BaseAddress = new Uri("https://localhost:7068/");
        }

        public Task<List<Usuario>> GetUsuarios()
            => _http.GetFromJsonAsync<List<Usuario>>("api/Usuarios");

        public Task<HttpResponseMessage> AddUsuario(Usuario u)
            => _http.PostAsJsonAsync("api/Usuarios", u);

        public Task<HttpResponseMessage> UpdateUsuario(int id, Usuario u)
            => _http.PutAsJsonAsync($"api/Usuarios/{id}", u);

        public Task<HttpResponseMessage> DeleteUsuario(int id)
            => _http.DeleteAsync($"api/Usuarios/{id}");
    }
}
