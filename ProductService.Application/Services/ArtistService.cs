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

        public ArtistService(IArtistRepository artistRepository, IMapper mapper)
        {
            _artistRepository = artistRepository;
            _mapper = mapper;
        }

        public async Task<ArtistDto> GetArtistByIdAsync(Guid id)
        {
            var artist = await _artistRepository.GetArtistByIdAsync(id);

            if (artist == null)
                throw new NotFoundException($"Artist with id '{id}' was not found.");

            return _mapper.Map<ArtistDto>(artist);
        }

        public async Task<List<ArtistDto>> GetArtistsAsync()
        {
            var artists = await _artistRepository.GetArtistsAsync();
            return _mapper.Map<List<ArtistDto>>(artists);
        }

        public async Task<ArtistDto> CreateArtistAsync(ArtistDto dto)
        {
            var artist = _mapper.Map<Artist>(dto);
            var created = await _artistRepository.CreateArtistAsync(artist);
            return _mapper.Map<ArtistDto>(created);
        }

        public async Task<ArtistDto> UpdateArtistAsync(Guid id, ArtistDto dto)
        {
            var artist = _mapper.Map<Artist>(dto);
            artist.Id = id;

            var updated = await _artistRepository.UpdateArtistAsync(artist);
            return _mapper.Map<ArtistDto>(updated);
        }

        public async Task<ArtistDto> DeleteArtistAsync(Guid id)
        {
            var deleted = await _artistRepository.DeleteArtistAsync(id);

            if (deleted == null)
                throw new NotFoundException($"Artist with id '{id}' was not found.");

            return _mapper.Map<ArtistDto>(deleted);
        }
    }
}
