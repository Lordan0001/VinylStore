using FluentValidation;
using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Application.Validation;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<AlbumDto> _validator;

        public AlbumService(IAlbumRepository albumRepository, IMapper mapper, IValidator<AlbumDto> validator)
        {
            _albumRepository = albumRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<AlbumDto> GetAlbumByIdAsync(Guid id)
        {
            var album = await _albumRepository.GetAlbumByIdAsync(id)
                ?? throw new NotFoundException("Album", id);

            return _mapper.Map<AlbumDto>(album);
        }

        public async Task<List<AlbumDto>> GetAlbumsAsync()
        {
            var albums = await _albumRepository.GetAlbumsAsync();
            return _mapper.Map<List<AlbumDto>>(albums);
        }

        public async Task<AlbumDto> CreateAlbumAsync(AlbumDto albumDto)
        {
            ValidationGuard.Validate(albumDto, _validator);

            var album = _mapper.Map<Album>(albumDto);
            var createdAlbum = await _albumRepository.CreateAlbumAsync(album);
            return _mapper.Map<AlbumDto>(createdAlbum);
        }

        public async Task<AlbumDto> UpdateAlbumAsync(AlbumDto albumDto)
        {
            ValidationGuard.Validate(albumDto, _validator);

            var existing = await _albumRepository.GetAlbumByIdAsync(albumDto.Id)
                ?? throw new NotFoundException("Album", albumDto.Id);

            _mapper.Map(albumDto, existing);
            var updatedAlbum = await _albumRepository.UpdateAlbumAsync(existing);

            return _mapper.Map<AlbumDto>(updatedAlbum);
        }

        public async Task<AlbumDto> DeleteAlbumAsync(Guid id)
        {
            var deletedAlbum = await _albumRepository.DeleteAlbumAsync(id)
                  ?? throw new NotFoundException("Album", id);

            return _mapper.Map<AlbumDto>(deletedAlbum);
        }
    }
}
