using AppWS.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AppWS.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "http://192.168.100.125/apiR/public/api/autos";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<Auto>> GetAutosAsync()
        {
            var response = await _httpClient.GetStringAsync(BaseUrl);
            return JsonConvert.DeserializeObject<List<Auto>>(response);
        }

        public async Task<Auto> GetAutoByIdAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"{BaseUrl}/{id}");
            return JsonConvert.DeserializeObject<Auto>(response);
        }

        public async Task<bool> AddAutoAsync(Auto auto)
        {
            var json = JsonConvert.SerializeObject(auto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{BaseUrl}/nuevo", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateAutoAsync(Auto auto)
        {
            var json = JsonConvert.SerializeObject(auto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{BaseUrl}/editar/{auto.Id}", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAutoAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/eliminar/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
