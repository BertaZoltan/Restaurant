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
    /// A rendelések lekérdezéséért, leadásáért és állapotkezeléséért felelős API kontroller.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly IMapper _mapper;
        private readonly IOrdersService _ordersService;

        /// <summary>
        /// Inicializálja az <see cref="OrdersController"/> új példányát.
        /// </summary>
        /// <param name="mapper">Objektumok közötti leképezésért felelős szolgáltatás.</param>
        /// <param name="ordersService">Rendelések üzleti logikáját kezelő szolgáltatás.</param>

        public OrdersController(IMapper mapper, IOrdersService ordersService)
        {
            _mapper = mapper;
            _ordersService = ordersService;
        }

        /// <summary>
        /// Visszaadja az összes leadott rendelés listáját.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <returns>Az összes rendelés listája (<see cref="OrderResponseDto"/>).</returns>
        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(List<OrderResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _ordersService.GetAllOrdersAsync();
            var ordersDto = _mapper.Map<List<OrderResponseDto>>(orders);

            return Ok(ordersDto);
        }

        /// <summary>
        /// Visszaad egy konkrét rendelést az egyedi azonosítója alapján.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont, amely a vendég által leadott rendelés állapotának nyomon követésére használható.
        /// </remarks>
        /// <param name="id">A rendelés egyedi adatbázis-azonosítója.</param>
        /// <returns>A keresett rendelés részletes adatai (<see cref="OrderResponseDto"/>).</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderById([FromRoute] int id)
        {
            var order = await _ordersService.GetOrderByIdAsync(id);
            var orderDto = _mapper.Map<OrderResponseDto>(order);

            return Ok(orderDto);
        }

        /// <summary>
        /// Új rendelést ad le egy nyitott asztali munkamenethez.
        /// </summary>
        /// <remarks>
        /// Nyilvánosan elérhető végpont. A rendelés csak létező, nyitott asztali munkamenethez adható le, legalább egy tétellel, és minden tételnek elérhetőnek kell lennie az étlapon.
        /// </remarks>
        /// <param name="orderRequestDto">A leadni kívánt rendelés adatai.</param>
        /// <returns>A létrehozott rendelés rögzített adatai (<see cref="OrderResponseDto"/>).</returns>
        [HttpPost]
        [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequestDto orderRequestDto)
        {
            var order = _mapper.Map<Order>(orderRequestDto);

            await _ordersService.AddAsync(order);

            var createdOrder = await _ordersService.GetOrderByIdAsync(order.Id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(createdOrder);

            return CreatedAtAction(nameof(GetOrderById), new { id = orderResponseDto.Id }, orderResponseDto);
        }

        /// <summary>
        /// Elutasít egy leadott rendelést a megadott indoklással.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont. Elutasítás csak <c>Submitted</c> állapotú rendelés esetén lehetséges, nem üres indoklás megadásával.
        /// </remarks>
        /// <param name="id">Az elutasítani kívánt rendelés egyedi azonosítója.</param>
        /// <param name="reason">A rendelés elutasításának szöveges indoklása (JSON karakterláncként).</param>
        /// <returns>Az elutasított rendelés frissített adatai (<see cref="OrderResponseDto"/>).</returns>
        [HttpPost("{id}/reject")]
        [Authorize]
        [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RejectOrder([FromRoute] int id, [FromBody] string reason)
        {
            await _ordersService.RejectOrderAsync(id, reason);

            var rejectedOrder = await _ordersService.GetOrderByIdAsync(id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(rejectedOrder);

            return Ok(orderResponseDto);
        }

        /// <summary>
        /// Módosítja egy rendelés feldolgozási állapotát a következő érvényes lépésre.
        /// </summary>
        /// <remarks>
        /// Kizárólag bejelentkezett személyzet számára elérhető végpont.
        /// </remarks>
        /// <param name="id">A módosítani kívánt rendelés egyedi azonosítója.</param>
        /// <param name="newStatus">A rendelés új állapota (<see cref="OrderStatus"/>).</param>
        /// <returns>A frissített állapotú rendelés adatai (<see cref="OrderResponseDto"/>).</returns>
        [HttpPatch("{id}/status")]
        [Authorize]
        [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ChangeOrderStatus([FromRoute] int id, [FromBody] OrderStatus newStatus)
        {
            await _ordersService.ChangeOrderStatusAsync(id, newStatus);

            var updatedOrder = await _ordersService.GetOrderByIdAsync(id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(updatedOrder);

            return Ok(orderResponseDto);
        }

    }
}
