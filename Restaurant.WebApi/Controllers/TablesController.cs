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
    /// Az éttermi asztalok és az asztali munkamenetek kezeléséért felelős API kontroller.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class TablesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITablesService _tablesService;

        /// <summary>
        /// Inicializálja a <see cref="TablesController"/> új példányát.
        /// </summary>
        /// <param name="mapper">Objektumok közötti leképezésért felelős szolgáltatás.</param>
        /// <param name="tablesService">Asztalok és munkamenetek üzleti logikáját kezelő szolgáltatás.</param>

        public TablesController(IMapper mapper, ITablesService tablesService)
        {
            _mapper = mapper;
            _tablesService = tablesService;
        }

        /// <summary>
        /// Visszaadja az étteremben nyilvántartott összes asztal listáját.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <returns>Az összes asztal listája (<see cref="TableResponseDto"/>).</returns>
        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(List<TableResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllTables()
        {
            var tables = await _tablesService.GetAllTablesAsync();
            var tablesDto = _mapper.Map<List<TableResponseDto>>(tables);

            return Ok(tablesDto);
        }

        /// <summary>
        /// Visszaad egy konkrét asztalt az egyedi azonosítója alapján.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">Az asztal egyedi azonosítója.</param>
        /// <returns>A keresett asztal adatai (<see cref="TableResponseDto"/>).</returns>
        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(TableResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTableById([FromRoute] int id)
        {
            var table = await _tablesService.GetTableByIdAsync(id);
            var tableDto = _mapper.Map<TableResponseDto>(table);

            return Ok(tableDto);
        }

        /// <summary>
        /// Visszaadja egy asztal adatait a vendég által megadott egyedi asztalkód alapján.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont. Ezzel a hívással tudnak a vendégek csatlakozni egy asztalhoz az asztalon található kód beírásával.
        /// </remarks>
        /// <param name="tableCode">Az asztalhoz tartozó egyedi, legalább 6 karakteres azonosító kód.</param>
        /// <returns>Az asztal adatai és aktuális munkamenete (<see cref="TableResponseDto"/>).</returns>
        [HttpGet("code/{tableCode}")]
        [ProducesResponseType(typeof(TableResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTableByTableCode([FromRoute] string tableCode)
        {
            var table = await _tablesService.GetTableByTableCodeAsync(tableCode);
            var tableDto = _mapper.Map<TableResponseDto>(table);

            return Ok(tableDto);
        }

        /// <summary>
        /// Visszaadja egy adott asztalhoz tartozó összes korábbi és jelenlegi munkamenetet.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">Az asztal egyedi adatbázis-azonosítója.</param>
        /// <returns>Az asztalhoz tartozó munkamenetek listája (<see cref="TableSessionResponseDto"/>).</returns>
        [HttpGet("{id}/sessions")]
        [Authorize]
        [ProducesResponseType(typeof(List<TableSessionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTableSessions([FromRoute] int id)
        {
            var sessions = await _tablesService.GetTableSessionsByTableAsync(id);
            var sessionsDto = _mapper.Map<List<TableSessionResponseDto>>(sessions);

            return Ok(sessionsDto);
        }

        /// <summary>
        /// Visszaadja egy asztal aktuálisan nyitott munkamenetét és az abban leadott rendeléseket.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont, amely a vendégfelületen a folyamatban lévő rendelések és a végösszeg követésére szolgál. Ha az asztal jelenleg nincs megnyitva, <c>404 Not Found</c> választ ad vissza.
        /// </remarks>
        /// <param name="id">Az asztal egyedi adatbázis-azonosítója.</param>
        /// <returns>Az aktuálisan nyitott asztali munkamenet adatai (<see cref="TableSessionResponseDto"/>).</returns>
        [HttpGet("{id}/sessions/current")]
        [ProducesResponseType(typeof(TableSessionResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCurrentTableSession([FromRoute] int id)
        {
            var session = await _tablesService.GetCurrentTableSessionByTableIdAsync(id);
            var sessionDto = _mapper.Map<TableSessionResponseDto>(session);

            return Ok(sessionDto);
        }

        /// <summary>
        /// Új asztalt hoz létre az étteremben.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont. Az asztal neve és asztalkódja egyedi kell legyen.
        /// </remarks>
        /// <param name="tableRequestDto">Az új asztal létrehozásához szükséges adatok.</param>
        /// <returns>A létrehozott asztal adatai (<see cref="TableResponseDto"/>).</returns>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(TableResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateTable([FromBody] TableRequestDto tableRequestDto)
        {
            var table = _mapper.Map<Table>(tableRequestDto);

            await _tablesService.AddAsync(table);

            var createdTable = await _tablesService.GetTableByIdAsync(table.Id);
            var tableResponseDto = _mapper.Map<TableResponseDto>(createdTable);

            return CreatedAtAction(nameof(GetTableById), new { id = tableResponseDto.Id }, tableResponseDto);
        }

        /// <summary>
        /// Megnyit egy zárt asztalt, új aktív munkamenetet indítva számára.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont. Már nyitott asztal újbóli megnyitása ütközést (<c>409 Conflict</c>) eredményez.
        /// </remarks>
        /// <param name="id">A megnyitni kívánt asztal egyedi azonosítója.</param>
        /// <returns>Az újonnan megnyitott asztali munkamenet adatai (<see cref="TableSessionResponseDto"/>).</returns>
        [HttpPost("{id}/open")]
        [Authorize]
        [ProducesResponseType(typeof(TableSessionResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> OpenTable([FromRoute] int id)
        {
            await _tablesService.OpenTableAsync(id);

            var session = await _tablesService.GetCurrentTableSessionByTableIdAsync(id);
            var sessionDto = _mapper.Map<TableSessionResponseDto>(session);

            return CreatedAtAction(nameof(GetCurrentTableSession), new { id }, sessionDto);
        }

        /// <summary>
        /// Lezár egy nyitott asztalt és annak aktuális munkamenetét.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont. A lezárással a munkamenet <c>ClosedAt</c> időbélyeget kap, és új rendelés már nem adható le rá.
        /// </remarks>
        /// <param name="id">A lezárni kívánt asztal egyedi azonosítója.</param>
        /// <returns>Sikeres lezárás esetén üres válasz (204 No Content).</returns>
        [HttpPost("{id}/close")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CloseTable([FromRoute] int id)
        {
            await _tablesService.CloseTableAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Módosítja egy meglévő asztal adatait.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">A módosítani kívánt asztal egyedi azonosítója.</param>
        /// <param name="tableRequestDto">Az asztal frissített adatai.</param>
        /// <returns>A frissített asztal adatai (<see cref="TableResponseDto"/>).</returns>
        [HttpPut("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(TableResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateTable([FromRoute] int id, [FromBody] TableRequestDto tableRequestDto)
        {
            var table = _mapper.Map<Table>(tableRequestDto);
            table.Id = id;

            await _tablesService.UpdateAsync(table);

            var updatedTable = await _tablesService.GetTableByIdAsync(id);
            var tableResponseDto = _mapper.Map<TableResponseDto>(updatedTable);

            return Ok(tableResponseDto);
        }

        /// <summary>
        /// Töröl egy asztalt a rendszerből.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont. Nyitott munkamenettel vagy korábbi előzményekkel rendelkező asztal törlése ütközést (<c>409 Conflict</c>) eredményezhet.
        /// </remarks>
        /// <param name="id">A törölni kívánt asztal egyedi azonosítója.</param>
        /// <returns>Sikeres törlés esetén üres válasz (204 No Content).</returns>
        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteTable([FromRoute] int id)
        {
            await _tablesService.DeleteAsync(id);
            return NoContent();
        }
    }
}
