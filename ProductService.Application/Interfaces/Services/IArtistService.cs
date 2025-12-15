using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IArtistService
    {
        Task<List<ArtistDto>> GetArtistsAsync();
        Task<ArtistDto> GetArtistByIdAsync(Guid id);
        Task<ArtistDto> CreateArtistAsync(ArtistDto Artist);
        Task<ArtistDto> UpdateArtistAsync(ArtistDto Artist);
        Task<ArtistDto> DeleteArtistAsync(Guid id);
    }
}
