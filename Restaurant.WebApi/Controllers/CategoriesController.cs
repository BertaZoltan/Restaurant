using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.DataAccess.Services;
using Restaurant.Shared.Models;

namespace Restaurant.WebApi.Controllers
{
    /// <summary>
    /// Az étlap kategóriáinak lekérdezéséért felelős API kontroller.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICategoriesService _categoriesService;

        /// <summary>
        /// Inicializálja a <see cref="CategoriesController"/> új példányát.
        /// </summary>
        /// <param name="mapper">Objektumok közötti leképezésért felelős szolgáltatás.</param>
        /// <param name="categoriesService">Étlap kategóriák üzleti logikáját kezelő szolgáltatás.</param>
        public CategoriesController(IMapper mapper, ICategoriesService categoriesService)
        {
            _mapper = mapper;
            _categoriesService = categoriesService;
        }

        /// <summary>
        /// Visszaadja az étlapon elérhető összes kategória listáját.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont. Az étlap kategóriánkénti csoportosításához, valamint új étlap tétel felvételekor a kategória kiválasztásához használható.
        /// </remarks>
        /// <returns>Az összes étlap kategória listája (<see cref="CategoryResponseDto"/>).</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<CategoryResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoriesService.GetAllCategoriesAsync();
            var categoriesDto = _mapper.Map<List<CategoryResponseDto>>(categories);

            return Ok(categoriesDto);
        }
    }
}
