using Mapster;
using ProductService.Application.Dto;
using ProductService.Domain.Models;

namespace ProductService.Application.Mapping
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Artist, ArtistDto>().TwoWays();
            config.NewConfig<Album, AlbumDto>().TwoWays();
            config.NewConfig<Stock, StockDto>().TwoWays();
            config.NewConfig<Vinyl, VinylDto>().TwoWays();

            config.NewConfig<CreateOrderRequestDto, OrderCreatedEvent>()
                 .Ignore(e => e.OrderId)
                 .Ignore(e => e.UnitPrice);
        }
    }
}
