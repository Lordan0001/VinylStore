using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class VinylService : IVinylService
    {
        private readonly IVinylRepository _vinylRepository;
        private readonly IMapper _mapper;

        public VinylService(IVinylRepository vinylRepository, IMapper mapper)
        {
            _vinylRepository = vinylRepository;
            _mapper = mapper;
        }

        public async Task<VinylDto> GetVinylById(Guid id)
        {
            var vinyl = await _vinylRepository.GetVinylById(id);

            if (vinyl == null)
                throw new NotFoundException($"Vinyl with id '{id}' was not found.");

            return _mapper.Map<VinylDto>(vinyl);
        }

        public async Task<List<VinylDto>> GetVinyls()
        {
            var vinyls = await _vinylRepository.GetVinyls();
            return _mapper.Map<List<VinylDto>>(vinyls);
        }

        public async Task<VinylDto> CreateVinyl(VinylDto dto)
        {
            var vinyl = _mapper.Map<Vinyl>(dto);
            var created = await _vinylRepository.CreateVinyl(vinyl);
            return _mapper.Map<VinylDto>(created);
        }

        public async Task<VinylDto> UpdateVinyl(Guid id, VinylDto dto)
        {
            var vinyl = _mapper.Map<Vinyl>(dto);
            vinyl.Id = id;

            var updated = await _vinylRepository.UpdateVinyl(vinyl);
            return _mapper.Map<VinylDto>(updated);
        }

        public async Task<VinylDto> DeleteVinyl(Guid id)
        {
            var deleted = await _vinylRepository.DeleteVinyl(id);

            if (deleted == null)
                throw new NotFoundException($"Vinyl with id '{id}' was not found.");

            return _mapper.Map<VinylDto>(deleted);
        }
    }
}
