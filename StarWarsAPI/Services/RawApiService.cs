using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarWarsAPI.Model;
using System.Text.Json;
using System.Net.WebSockets;


namespace StarWarsAPI.Services
{
    public class RawApiService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://swapi.dev/api";

        private readonly JsonSerializerOptions _jsonOptions;

        public RawApiService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        // Carga la lista de planetas paginada (usa 1-based index)
        public async Task<PlanetListResponse?> GetPlanetsAsync(int page = 1)
        {
            try
            {
                var url = $"{BaseUrl}/planets/?page={page}";

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PlanetListResponse>(json, _jsonOptions);
                }
                else
                {
                    Console.WriteLine($"Error en GetPlanetsAsync: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching planets: {ex.Message}");
                return null;
            }
        }

        // Busca un planeta por nombre
        public async Task<PlanetListResponse?> SearchPlanetAsync(string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query)) return null;

                var nombreLimpio = query.ToLower().Trim();

                // SWAPI soporta búsqueda mediante el parámetro '?search='
                var url = $"{BaseUrl}/planets/?search={nombreLimpio}";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<PlanetListResponse>(json, _jsonOptions);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching planet: {ex.Message}");
                return null;
            }
        }
    }
}