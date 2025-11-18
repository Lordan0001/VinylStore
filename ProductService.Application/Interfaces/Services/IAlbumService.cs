using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IAlbumService
    {
        Task<List<AlbumDto>> GetAlbums();
        Task<AlbumDto> GetAlbumById(Guid id);
        Task<AlbumDto> CreateAlbum(AlbumDto Album);
        Task<AlbumDto> UpdateAlbum(Guid id, AlbumDto Album);
        Task<AlbumDto> DeleteAlbum(Guid id);
    }
}
