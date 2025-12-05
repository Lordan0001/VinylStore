using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dto;
using OrderService.Application.Interfaces.Services;

namespace OrderService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("orders/{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(Guid id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            return Ok(order);
        }

        [HttpGet("orders")]
        public async Task<ActionResult<List<OrderDto>>> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        [HttpPost("orders")]
        public async Task<ActionResult<OrderDto>> CreateOrder(OrderDto orderDto)
        {
            var createdOrder = await _orderService.CreateOrderAsync(orderDto);
            return Ok(createdOrder);
        }

        [HttpPut("orders/{id:guid}")]
        public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id, OrderDto orderDto)
        {
            var updatedOrder = await _orderService.UpdateOrderAsync(id, orderDto);
            return Ok(updatedOrder);
        }

        [HttpDelete("orders/{id:guid}")]
        public async Task<ActionResult> DeleteOrder(Guid id)
        {
            var deletedOrder = await _orderService.DeleteOrderAsync(id);
            return Ok(deletedOrder);
        }

    }
}
