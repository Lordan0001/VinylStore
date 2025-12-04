using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrderService.Application.Interfaces.Services
{
    public interface IQueueMessageHandler
    {
        Task HandleAsync(BasicDeliverEventArgs args, IChannel channel);

    }
}
