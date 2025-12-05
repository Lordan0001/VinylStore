using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IArtistRepository
    {
        Task<List<Artist>> GetArtistsAsync();
        Task<Artist> GetArtistByIdAsync(Guid id);
        Task<Artist> CreateArtistAsync(Artist Artist);
        Task<Artist> UpdateArtistAsync(Artist Artist);
        Task<Artist> DeleteArtistAsync(Guid id);
    }
}
