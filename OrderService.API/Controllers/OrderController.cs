using MediatR;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Dto.Order;
using OrderService.Application.Orders.Commands.CreateOrder;
using OrderService.Application.Orders.Commands.DeleteOrder;
using OrderService.Application.Orders.Commands.UpdateOrder;
using OrderService.Application.Orders.Queries.GetAllOrders;
using OrderService.Application.Orders.Queries.GetOrderById;

namespace OrderService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("orders/{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(id), ct);
            return Ok(result);
        }

        [HttpGet("orders")]
        public async Task<ActionResult<List<OrderDto>>> GetAllOrders(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetAllOrdersQuery(), ct);
            return Ok(result);
        }

        [HttpPost("orders")]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto dto, CancellationToken ct)
        {
            var result = await _mediator.Send(new CreateOrderCommand(dto), ct);
            return Ok(result);
        }
        [HttpPut("orders/{id:guid}")]
        public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id, UpdateOrderDto dto, CancellationToken ct)
        {
            var result = await _mediator.Send(new UpdateOrderCommand(id, dto), ct);
            return Ok(result);
        }

        [HttpDelete("orders/{id:guid}")]
        public async Task<ActionResult> DeleteOrder(Guid id, CancellationToken ct)
        {
            var deletedOrder = await _mediator.Send(new DeleteOrderCommand(id), ct);
            return Ok(deletedOrder);
        }
    }
}
