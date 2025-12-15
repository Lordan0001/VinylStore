using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IOrderCreationService
    {
          Task<string> CreateOrderAsync(CreateOrderRequestDto orderDto);
    }
}
