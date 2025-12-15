using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderSendController : ControllerBase
    {
        private readonly IOrderCreationService _creatinonService;
        public OrderSendController(IOrderCreationService creatinonService)
        {
            _creatinonService = creatinonService;
        }
        [HttpPost("send")]
        public async Task<IActionResult> Send(CreateOrderRequestDto dto)
        {
            await _creatinonService.CreateOrderAsync(dto);
            return Ok("Order sent to RabbitMQ");
        }
    }
}
