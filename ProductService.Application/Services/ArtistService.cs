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
                ?? throw new NotFoundException($"Artist with id '{id}' was not found.");

            return _mapper.Map<ArtistDto>(artist);
        }

        public async Task<List<ArtistDto>> GetArtistsAsync()
        {
            var artists = await _artistRepository.GetArtistsAsync();

            return _mapper.Map<List<ArtistDto>>(artists);
        }

        public async Task<ArtistDto> CreateArtistAsync(ArtistDto artistDto)
        {
            ValidationResult result = await _validator.ValidateAsync(artistDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var artist = _mapper.Map<Artist>(artistDto);
            var created = await _artistRepository.CreateArtistAsync(artist);

            return _mapper.Map<ArtistDto>(created);
        }

        public async Task<ArtistDto> UpdateArtistAsync(ArtistDto artistDto)
        {
            if (artistDto == null) throw new FluentValidation.ValidationException("ArtistDto is null");

            ValidationResult result = await _validator.ValidateAsync(artistDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var existing = await _artistRepository.GetArtistByIdAsync(artistDto.Id)
                ?? throw new NotFoundException($"Artist with id '{artistDto.Id}' was not found.");
            _mapper.Map(artistDto, existing);
            var updated = await _artistRepository.UpdateArtistAsync(existing);

            return _mapper.Map<ArtistDto>(updated);
        }

        public async Task<ArtistDto> DeleteArtistAsync(Guid id)
        {
            var deleted = await _artistRepository.DeleteArtistAsync(id)
                ?? throw new NotFoundException($"Artist with id '{id}' was not found.");

            return _mapper.Map<ArtistDto>(deleted);
        }
    }
}
