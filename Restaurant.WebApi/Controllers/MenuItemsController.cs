using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant.DataAccess.Models;
using Restaurant.DataAccess.Services;
using Restaurant.Shared.Models;

namespace Restaurant.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        private IMapper _mapper;
        private IMenuItemsService _menuItemsService;

        public MenuItemsController(IMapper mapper, IMenuItemsService menuItemsService)
        {
            _mapper = mapper;
            _menuItemsService = menuItemsService;
        }

        [HttpGet]
        [Route("{id}")]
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

        [HttpGet]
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

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateMenuItem([FromBody] MenuItemRequestDto menuItemRequestDto)
        {
            var menuItem = _mapper.Map<MenuItem>(menuItemRequestDto);

            await _menuItemsService.AddAsync(menuItem);

            var menuItemResponseDto = _mapper.Map<MenuItemResponseDto>(await _menuItemsService.GetMenuItemByIdAsync(menuItem.Id));

            return CreatedAtAction(nameof(GetMenuItemById), new { id = menuItemResponseDto.Id }, menuItemResponseDto);
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateMenuItem([FromRoute] int id, [FromBody] MenuItemRequestDto menuItemRequestDto)
        {
            var menuItem = _mapper.Map<MenuItem>(menuItemRequestDto);

            menuItem.Id = id;

            await _menuItemsService.UpdateAsync(menuItem);

            var menuItemResponseDto = _mapper.Map<MenuItemResponseDto>(await _menuItemsService.GetMenuItemByIdAsync(menuItem.Id));

            return Ok(menuItemResponseDto);
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteMenuItem([FromRoute] int id)
        {
            await _menuItemsService.DeleteAsync(id);
            return NoContent();
        }



    }
}
