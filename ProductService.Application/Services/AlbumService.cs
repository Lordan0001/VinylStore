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

        public async Task<AlbumDto> GetAlbumById(Guid id)
        {
            var album = await _albumRepository.GetAlbumById(id);

            if (album == null)
                throw new NotFoundException($"Album with id '{id}' was not found.");

            return _mapper.Map<AlbumDto>(album);
        }

        public async Task<List<AlbumDto>> GetAlbums()
        {
            var albums = await _albumRepository.GetAlbums();
            return _mapper.Map<List<AlbumDto>>(albums);
        }

        public async Task<AlbumDto> CreateAlbum(AlbumDto albumDto)
        {
            var album = _mapper.Map<Album>(albumDto);
            var createdAlbum = await _albumRepository.CreateAlbum(album);
            return _mapper.Map<AlbumDto>(createdAlbum);
        }

        public async Task<AlbumDto> UpdateAlbum(Guid id, AlbumDto albumDto)
        {
            var album = _mapper.Map<Album>(albumDto);
            album.Id = id;

            var updatedAlbum = await _albumRepository.UpdateAlbum(album);
            return _mapper.Map<AlbumDto>(updatedAlbum);
        }

        public async Task<AlbumDto> DeleteAlbum(Guid id)
        {
            var deletedAlbum = await _albumRepository.DeleteAlbum(id);

            if (deletedAlbum == null)
                throw new NotFoundException($"Album with id '{id}' was not found.");

            return _mapper.Map<AlbumDto>(deletedAlbum);
        }

    }
}
