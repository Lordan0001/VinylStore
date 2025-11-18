using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IAlbumRepository
    {
        Task<List<Album>> GetAlbums();
        Task<Album> GetAlbumById(Guid id);
        Task<Album> CreateAlbum(Album Album);
        Task<Album> UpdateAlbum(Album Album);
        Task<Album> DeleteAlbum(Guid id);
    }
}
