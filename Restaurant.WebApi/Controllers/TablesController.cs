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
    public class TablesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITablesService _tablesService;

        public TablesController(IMapper mapper, ITablesService tablesService)
        {
            _mapper = mapper;
            _tablesService = tablesService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllTables()
        {
            var tables = await _tablesService.GetAllTablesAsync();
            var tablesDto = _mapper.Map<List<TableResponseDto>>(tables);

            return Ok(tablesDto);
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetTableById([FromRoute] int id)
        {
            var table = await _tablesService.GetTableByIdAsync(id);
            var tableDto = _mapper.Map<TableResponseDto>(table);

            return Ok(tableDto);
        }

        [HttpGet("code/{tableCode}")]
        public async Task<IActionResult> GetTableByTableCode([FromRoute] string tableCode)
        {
            var table = await _tablesService.GetTableByTableCodeAsync(tableCode);
            var tableDto = _mapper.Map<TableResponseDto>(table);

            return Ok(tableDto);
        }

        [HttpGet("{id}/sessions")]
        [Authorize]
        public async Task<IActionResult> GetTableSessions([FromRoute] int id)
        {
            var sessions = await _tablesService.GetTableSessionsByTableAsync(id);
            var sessionsDto = _mapper.Map<List<TableSessionResponseDto>>(sessions);

            return Ok(sessionsDto);
        }

        [HttpGet("{id}/sessions/current")]
        public async Task<IActionResult> GetCurrentTableSession([FromRoute] int id)
        {
            var session = await _tablesService.GetCurrentTableSessionByTableIdAsync(id);
            var sessionDto = _mapper.Map<TableSessionResponseDto>(session);

            return Ok(sessionDto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateTable([FromBody] TableRequestDto tableRequestDto)
        {
            var table = _mapper.Map<Table>(tableRequestDto);

            await _tablesService.AddAsync(table);

            var createdTable = await _tablesService.GetTableByIdAsync(table.Id);
            var tableResponseDto = _mapper.Map<TableResponseDto>(createdTable);

            return CreatedAtAction(nameof(GetTableById), new { id = tableResponseDto.Id }, tableResponseDto);
        }

        [HttpPost("{id}/open")]
        [Authorize]
        public async Task<IActionResult> OpenTable([FromRoute] int id)
        {
            await _tablesService.OpenTableAsync(id);

            var session = await _tablesService.GetCurrentTableSessionByTableIdAsync(id);
            var sessionDto = _mapper.Map<TableSessionResponseDto>(session);

            return CreatedAtAction(nameof(GetCurrentTableSession), new { id }, sessionDto);
        }

        [HttpPost("{id}/close")]
        [Authorize]
        public async Task<IActionResult> CloseTable([FromRoute] int id)
        {
            await _tablesService.CloseTableAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateTable([FromRoute] int id, [FromBody] TableRequestDto tableRequestDto)
        {
            var table = _mapper.Map<Table>(tableRequestDto);
            table.Id = id;

            await _tablesService.UpdateAsync(table);

            var updatedTable = await _tablesService.GetTableByIdAsync(id);
            var tableResponseDto = _mapper.Map<TableResponseDto>(updatedTable);

            return Ok(tableResponseDto);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteTable([FromRoute] int id)
        {
            await _tablesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
