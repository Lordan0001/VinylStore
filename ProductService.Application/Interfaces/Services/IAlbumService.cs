using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IAlbumService
    {
        Task<List<AlbumDto>> GetAlbumsAsync();
        Task<AlbumDto> GetAlbumByIdAsync(Guid id);
        Task<AlbumDto> CreateAlbumAsync(AlbumDto Album);
        Task<AlbumDto> UpdateAlbumAsync(Guid id, AlbumDto Album);
        Task<AlbumDto> DeleteAlbumAsync(Guid id);
    }
}
