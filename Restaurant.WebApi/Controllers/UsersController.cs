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
    /// A személyzeti felhasználók hitelesítéséért felelős API kontroller.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private IMapper _mapper;
        private IUsersService _usersService;

        /// <summary>
        /// Inicializálja a <see cref="UsersController"/> új példányát.
        /// </summary>
        /// <param name="mapper">Objektumok közötti leképezésért felelős szolgáltatás.</param>
        /// <param name="usersService">Felhasználók hitelesítését és kezelését végző szolgáltatás.</param>

        public UsersController(IMapper mapper, IUsersService usersService)
        {
            _mapper = mapper;
            _usersService = usersService;
        }

        /// <summary>
        /// Hitelesíti a személyzeti felhasználót e-mail cím és jelszó alapján, majd JWT Bearer tokent állít ki.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont.
        /// </remarks>
        /// <param name="userRequestDto">A bejelentkezéshez szükséges hitelesítő adatok.</param>
        /// <returns>A bejelentkezett felhasználó adatai és a kiállított JWT token (<see cref="UserResponseDto"/>).</returns>
        [HttpPost]
        [Route("login")]
        [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] UserRequestDto userRequestDto)
        {
            var (authToken, user) = await _usersService.LoginAsync(userRequestDto.Email, userRequestDto.Password);

            var response = _mapper.Map<UserResponseDto>(user);
            response.AuthToken = authToken;

            return Ok(response);
        }

        /// <summary>
        /// Kijelentkezteti az aktuálisan hitelesített személyzeti felhasználót.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <returns>Sikeres kijelentkezés esetén üres válasz (204 No Content).</returns>
        [HttpPost]
        [Route("logout")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Logout()
        {
            await _usersService.LogoutAsync();
            return NoContent();
        }


    }
}
