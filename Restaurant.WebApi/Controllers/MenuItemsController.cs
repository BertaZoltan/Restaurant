using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.DataAccess.Models;
using Restaurant.DataAccess.Services;
using Restaurant.Shared.Models;

namespace Restaurant.WebApi.Controllers
{
    /// <summary>
    /// Az étlap tételeinek lekérdezéséért és kezeléséért felelős API kontroller.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        private IMapper _mapper;
        private IMenuItemsService _menuItemsService;

        /// <summary>
        /// Inicializálja a <see cref="MenuItemsController"/> új példányát.
        /// </summary>
        /// <param name="mapper">Objektumok közötti leképezésért felelős szolgáltatás.</param>
        /// <param name="menuItemsService">Étlap tételek üzleti logikáját kezelő szolgáltatás.</param>

        public MenuItemsController(IMapper mapper, IMenuItemsService menuItemsService)
        {
            _mapper = mapper;
            _menuItemsService = menuItemsService;
        }

        /// <summary>
        /// Visszaad egy konkrét étlap tételt az egyedi azonosítója alapján.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont.
        /// </remarks>
        /// <param name="id">Az étlap tétel egyedi azonosítója.</param>
        /// <returns>A keresett étlap tétel adatai (<see cref="MenuItemResponseDto"/>).</returns>
        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMenuItemById([FromRoute] int id)
        {
            var menuItem = await _menuItemsService.GetMenuItemByIdAsync(id);

            if (menuItem is null)
            {
                return NotFound();
            }

            var menuItemResponseDto = _mapper.Map<MenuItemResponseDto>(menuItem);

            return Ok(menuItemResponseDto);
        }

        /// <summary>
        /// Visszaadja az étlap tételeinek listáját, opcionálisan kategória és elérhetőség szerint szűrve.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont.
        /// </remarks>
        /// <param name="category">Opcionális kategória név, amelyre a lista szűrhető.</param>
        /// <param name="onlyAvailable">Jelzi, hogy csak az elérhető tételek jelenjenek-e meg (alapértelmezetten <c>true</c>).</param>
        /// <returns>A szűrési feltételeknek megfelelő étlap tételek listája (<see cref="MenuItemResponseDto"/>).</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<MenuItemResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMenuItems([FromQuery] string? category = null, [FromQuery] bool onlyAvailable = true)
        {
            if (!onlyAvailable && User.Identity?.IsAuthenticated != true)
            {
                onlyAvailable = true;
            }

            var menuItems = await _menuItemsService.GetAvailableMenuItemsAsync(category);
            if (!onlyAvailable)
            {
                menuItems = menuItems.Concat(await _menuItemsService.GetUnavailableMenuItemsAsync(category)).ToList();
            }
            var menuItemsDto = _mapper.Map<List<MenuItemResponseDto>>(menuItems);

            return Ok(menuItemsDto);
        }

        /// <summary>
        /// Új ételt vagy italt vesz fel az étlapra.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="menuItemRequestDto">Az új étlap tétel létrehozásához szükséges adatok.</param>
        /// <returns>A létrehozott étlap tétel adatai (<see cref="MenuItemResponseDto"/>).</returns>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateMenuItem([FromBody] MenuItemRequestDto menuItemRequestDto)
        {
            var menuItem = _mapper.Map<MenuItem>(menuItemRequestDto);

            await _menuItemsService.AddAsync(menuItem);

            var menuItemResponseDto = _mapper.Map<MenuItemResponseDto>(await _menuItemsService.GetMenuItemByIdAsync(menuItem.Id));

            return CreatedAtAction(nameof(GetMenuItemById), new { id = menuItemResponseDto.Id }, menuItemResponseDto);
        }

        /// <summary>
        /// Módosítja egy meglévő étlap tétel adatait.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">A módosítani kívánt étlap tétel egyedi azonosítója.</param>
        /// <param name="menuItemRequestDto">Az étlap tétel frissített adatai.</param>
        /// <returns>A frissített étlap tétel adatai (<see cref="MenuItemResponseDto"/>).</returns>
        [HttpPut]
        [Route("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(MenuItemResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateMenuItem([FromRoute] int id, [FromBody] MenuItemRequestDto menuItemRequestDto)
        {
            var menuItem = _mapper.Map<MenuItem>(menuItemRequestDto);

            menuItem.Id = id;

            await _menuItemsService.UpdateAsync(menuItem);

            var menuItemResponseDto = _mapper.Map<MenuItemResponseDto>(await _menuItemsService.GetMenuItemByIdAsync(menuItem.Id));

            return Ok(menuItemResponseDto);
        }

        /// <summary>
        /// Töröl egy étlap tételt az étlapról.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">A törölni kívánt étlap tétel egyedi azonosítója.</param>
        /// <returns>Sikeres törlés esetén üres válasz (204 No Content).</returns>
        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteMenuItem([FromRoute] int id)
        {
            await _menuItemsService.DeleteAsync(id);
            return NoContent();
        }



    }
}
