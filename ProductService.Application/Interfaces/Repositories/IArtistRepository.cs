using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IArtistRepository
    {
        Task<List<Artist>> GetArtists();
        Task<Artist> GetArtistById(Guid id);
        Task<Artist> CreateArtist(Artist Artist);
        Task<Artist> UpdateArtist(Artist Artist);
        Task<Artist> DeleteArtist(Guid id);
    }
}
