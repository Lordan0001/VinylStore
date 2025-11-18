using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IArtistService
    {
        Task<List<ArtistDto>> GetArtists();
        Task<ArtistDto> GetArtistById(Guid id);
        Task<ArtistDto> CreateArtist(ArtistDto Artist);
        Task<ArtistDto> UpdateArtist(Guid id, ArtistDto Artist);
        Task<ArtistDto> DeleteArtist(Guid id);
    }
}
