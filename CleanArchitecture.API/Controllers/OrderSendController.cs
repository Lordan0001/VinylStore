using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderSendController : ControllerBase
    {
        private readonly IRabbitMqPublisher _publisher;
        public OrderSendController(IRabbitMqPublisher publisher)
        {
            _publisher = publisher;
        }
        [HttpPost("send")]
        public async Task<IActionResult> Send(OrderDto dto)
        {
            await _publisher.PublishAsync(dto);
            return Ok("Order sent to RabbitMQ");
        }
    }
}
