using System.Net.Http;
using System.Text.Json;
using PokeMVC.Models;

namespace PokeMVC.Services
{
    public class PokeApiService
    {
        private readonly HttpClient _httpClient;

        public PokeApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
        }

        public async Task<PokemonResponse> GetPokemonsAsync(int offset = 0, int limit = 20)
        {
            var response = await _httpClient.GetAsync($"pokemon?offset={offset}&limit={limit}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<PokemonResponse>(json, options)!;
        }

        public async Task<PokemonDetails> GetPokemonDetailsAsync(string name)
        {
            var response = await _httpClient.GetAsync($"pokemon/{name}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<PokemonDetails>(json, options)!;
        }
    }
}
