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
    public class OrdersController : ControllerBase
    {

        private readonly IMapper _mapper;
        private readonly IOrdersService _ordersService;

        public OrdersController(IMapper mapper, IOrdersService ordersService)
        {
            _mapper = mapper;
            _ordersService = ordersService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _ordersService.GetAllOrdersAsync();
            var ordersDto = _mapper.Map<List<OrderResponseDto>>(orders);

            return Ok(ordersDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById([FromRoute] int id)
        {
            var order = await _ordersService.GetOrderByIdAsync(id);
            var orderDto = _mapper.Map<OrderResponseDto>(order);

            return Ok(orderDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequestDto orderRequestDto)
        {
            var order = _mapper.Map<Order>(orderRequestDto);

            await _ordersService.AddAsync(order);

            var createdOrder = await _ordersService.GetOrderByIdAsync(order.Id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(createdOrder);

            return CreatedAtAction(nameof(GetOrderById), new { id = orderResponseDto.Id }, orderResponseDto);
        }

        [HttpPost("{id}/reject")]
        [Authorize]
        public async Task<IActionResult> RejectOrder([FromRoute] int id, [FromBody] string reason)
        {
            await _ordersService.RejectOrderAsync(id, reason);

            var rejectedOrder = await _ordersService.GetOrderByIdAsync(id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(rejectedOrder);

            return Ok(orderResponseDto);
        }

        [HttpPatch("{id}/status")]
        [Authorize]
        public async Task<IActionResult> ChangeOrderStatus([FromRoute] int id, [FromBody] OrderStatus newStatus)
        {
            await _ordersService.ChangeOrderStatusAsync(id, newStatus);

            var updatedOrder = await _ordersService.GetOrderByIdAsync(id);
            var orderResponseDto = _mapper.Map<OrderResponseDto>(updatedOrder);

            return Ok(orderResponseDto);
        }

    }
}
