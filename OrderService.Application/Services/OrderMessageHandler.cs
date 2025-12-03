//using MapsterMapper;
//using Microsoft.Extensions.DependencyInjection;
//using OrderService.Application.Dto;
//using OrderService.Application.Interfaces.Repositories;
//using OrderService.Application.Interfaces.Services;
//using OrderService.Domain.Models;

//namespace OrderService.Application.Services
//{
//    public class OrderMessageHandler : IMessageHandler<OrderDto>, IMessageHandler
//    {
//        public async Task HandleAsync(OrderDto dto, IServiceProvider scope, CancellationToken token)
//        {
//            var mapper = scope.GetRequiredService<IMapper>();
//            var repo = scope.GetRequiredService<IOrderRepository>();

//            var order = mapper.Map<Order>(dto);
//            await repo.CreateOrder(order);
//        }
//    }
//}
