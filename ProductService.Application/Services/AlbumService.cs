using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;
        private readonly IMapper _mapper;

        public AlbumService(IAlbumRepository albumRepository, IMapper mapper)
        {
            _albumRepository = albumRepository;
            _mapper = mapper;
        }

        public async Task<AlbumDto> GetAlbumByIdAsync(Guid id)
        {
            var album = await _albumRepository.GetAlbumByIdAsync(id);

            if (album == null)
                throw new NotFoundException($"Album with id '{id}' was not found.");

            return _mapper.Map<AlbumDto>(album);
        }

        public async Task<List<AlbumDto>> GetAlbumsAsync()
        {
            var albums = await _albumRepository.GetAlbumsAsync();
            return _mapper.Map<List<AlbumDto>>(albums);
        }

        public async Task<AlbumDto> CreateAlbumAsync(AlbumDto albumDto)
        {
            var album = _mapper.Map<Album>(albumDto);
            var createdAlbum = await _albumRepository.CreateAlbumAsync(album);
            return _mapper.Map<AlbumDto>(createdAlbum);
        }

        public async Task<AlbumDto> UpdateAlbumAsync(Guid id, AlbumDto albumDto)
        {
            var album = _mapper.Map<Album>(albumDto);
            album.Id = id;

            var updatedAlbum = await _albumRepository.UpdateAlbumAsync(album);
            return _mapper.Map<AlbumDto>(updatedAlbum);
        }

        public async Task<AlbumDto> DeleteAlbumAsync(Guid id)
        {
            var deletedAlbum = await _albumRepository.DeleteAlbumAsync(id);

            if (deletedAlbum == null)
                throw new NotFoundException($"Album with id '{id}' was not found.");

            return _mapper.Map<AlbumDto>(deletedAlbum);
        }

    }
}
