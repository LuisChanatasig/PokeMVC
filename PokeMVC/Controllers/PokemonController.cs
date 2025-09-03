using Microsoft.AspNetCore.Mvc;
using PokeMVC.Services;

namespace PokeMVC.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokeApiService _pokeApiService;

        public PokemonController(PokeApiService pokeApiService)
        {
            _pokeApiService = pokeApiService;
        }
        public async Task<IActionResult> Index(int offset = 0, int limit = 20)
        {
            var pokemons = await _pokeApiService.GetPokemonsAsync(offset, limit);

            ViewBag.Offset = offset;
            ViewBag.Limit = limit;
            ViewBag.Total = pokemons.Count;
            ViewBag.HasNext = pokemons.Next != null;
            ViewBag.HasPrevious = pokemons.Previous != null;

            return View(pokemons.Results);
        }

        public async Task<IActionResult> Details(string name)
        {
            var pokemon = await _pokeApiService.GetPokemonDetailsAsync(name);
            return View(pokemon);
        }
    }
}
