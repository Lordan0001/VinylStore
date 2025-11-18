using AutoMapper;
using ProductService.Application.Dto;
using ProductService.Domain.Models;

namespace ProductService.Application
{
    public class MapProfiles : Profile
    {
        public MapProfiles()
        {
            CreateMap<Artist, ArtistDto>();
            CreateMap<ArtistDto, Artist>();

            CreateMap<Album, AlbumDto>();
            CreateMap<AlbumDto, Album>();

            CreateMap<Stock, StockDto>();
            CreateMap<StockDto, Stock>();

            CreateMap<Vinyl, VinylDto>();
            CreateMap<VinylDto, Vinyl>();

        }
    }
}
