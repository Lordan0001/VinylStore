using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IAlbumRepository
    {
        Task<bool> ExistsByIdAsync(Guid id);
        Task<List<Album>> GetAlbumsAsync();
        Task<Album> GetAlbumByIdAsync(Guid id);
        Task<Album> CreateAlbumAsync(Album Album);
        Task<Album> UpdateAlbumAsync(Album Album);
        Task<Album> DeleteAlbumAsync(Guid id);
    }
}
