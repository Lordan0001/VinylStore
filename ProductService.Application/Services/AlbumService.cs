using FluentValidation;
using FluentValidation.Results;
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
        private readonly IValidator<AlbumDto> _validator;


        public AlbumService(IAlbumRepository albumRepository, IMapper mapper, IValidator<AlbumDto> validator)
        {
            _albumRepository = albumRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<AlbumDto> GetAlbumByIdAsync(Guid id)
        {
            var album = await _albumRepository.GetAlbumByIdAsync(id) ??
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
            ValidationResult result = await _validator.ValidateAsync(albumDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var album = _mapper.Map<Album>(albumDto);
            var createdAlbum = await _albumRepository.CreateAlbumAsync(album);
            return _mapper.Map<AlbumDto>(createdAlbum);
        }

        public async Task<AlbumDto> UpdateAlbumAsync(AlbumDto albumDto)
        {
            ValidationResult result = await _validator.ValidateAsync(albumDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var existing = await _albumRepository.GetAlbumByIdAsync(albumDto.Id) ?? 
                throw new NotFoundException($"'{albumDto.Id}' was not found.");

            _mapper.Map(albumDto, existing);
            var updatedAlbum = await _albumRepository.UpdateAlbumAsync(existing);
            return _mapper.Map<AlbumDto>(updatedAlbum);
        }

        public async Task<AlbumDto> DeleteAlbumAsync(Guid id)
        {
            var deletedAlbum = await _albumRepository.DeleteAlbumAsync(id);

            return _mapper.Map<AlbumDto>(deletedAlbum);
        }
    }
}
