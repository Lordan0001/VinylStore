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
    public class ArtistService : IArtistService
    {
        private readonly IArtistRepository _artistRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<ArtistDto> _validator;

        public ArtistService(IArtistRepository artistRepository, IMapper mapper, IValidator<ArtistDto> validator)
        {
            _artistRepository = artistRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<ArtistDto> GetArtistByIdAsync(Guid id)
        {
            var artist = await _artistRepository.GetArtistByIdAsync(id)
                ?? throw new NotFoundException("Artist", id);

            return _mapper.Map<ArtistDto>(artist);
        }

        public async Task<List<ArtistDto>> GetArtistsAsync()
        {
            var artists = await _artistRepository.GetArtistsAsync();

            return _mapper.Map<List<ArtistDto>>(artists);
        }

        public async Task<ArtistDto> CreateArtistAsync(ArtistDto artistDto)
        {
            ValidationGuard.Validate(artistDto, _validator);

            var artist = _mapper.Map<Artist>(artistDto);
            var created = await _artistRepository.CreateArtistAsync(artist);

            return _mapper.Map<ArtistDto>(created);
        }

        public async Task<ArtistDto> UpdateArtistAsync(ArtistDto artistDto)
        {
            ValidationGuard.Validate(artistDto, _validator);

            var existing = await _artistRepository.GetArtistByIdAsync(artistDto.Id)
                ?? throw new NotFoundException("Artist", artistDto.Id);

            _mapper.Map(artistDto, existing);
            var updated = await _artistRepository.UpdateArtistAsync(existing);

            return _mapper.Map<ArtistDto>(updated);
        }

        public async Task<ArtistDto> DeleteArtistAsync(Guid id)
        {
            var deleted = await _artistRepository.DeleteArtistAsync(id)
                ?? throw new NotFoundException("Artist", id);

            return _mapper.Map<ArtistDto>(deleted);
        }
    }
}
