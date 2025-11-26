using Mapster;
using ProductService.Application.Dto;
using ProductService.Domain.Models;

namespace ProductService.Application.Mapping
{
    public class MappingRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Artist, ArtistDto>();
            config.NewConfig<ArtistDto, Artist>();

            config.NewConfig<Album, AlbumDto>();
            config.NewConfig<AlbumDto, Album>();

            config.NewConfig<Stock, StockDto>();
            config.NewConfig<StockDto, Stock>();

            config.NewConfig<Vinyl, VinylDto>();
            config.NewConfig<VinylDto, Vinyl>();
        }
    }
}
