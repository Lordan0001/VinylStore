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
    public class VinylService : IVinylService
    {
        private readonly IVinylRepository _vinylRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<VinylDto> _validator;

        public VinylService(IVinylRepository vinylRepository, IMapper mapper, IValidator<VinylDto> validator)
        {
            _vinylRepository = vinylRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<VinylDto> GetVinylByIdAsync(Guid id)
        {
            var vinyl = await _vinylRepository.GetVinylByIdAsync(id)
                ?? throw new NotFoundException("Vinyl", id);

            return _mapper.Map<VinylDto>(vinyl);
        }

        public async Task<List<VinylDto>> GetVinylsAsync()
        {
            var vinyls = await _vinylRepository.GetVinylsAsync();
            return _mapper.Map<List<VinylDto>>(vinyls);
        }

        public async Task<VinylDto> CreateVinylAsync(VinylDto vinylDto)
        {
            ValidationGuard.Validate(vinylDto, _validator);

            var vinyl = _mapper.Map<Vinyl>(vinylDto);
            var created = await _vinylRepository.CreateVinylAsync(vinyl);

            return _mapper.Map<VinylDto>(created);
        }

        public async Task<VinylDto> UpdateVinylAsync(VinylDto vinylDto)
        {
            ValidationGuard.Validate(vinylDto, _validator);

            var existing = await _vinylRepository.GetVinylByIdAsync(vinylDto.Id)
                ?? throw new NotFoundException("Vinyl", vinylDto.Id);

            _mapper.Map(vinylDto, existing);
            var updated = await _vinylRepository.UpdateVinylAsync(existing);
            return _mapper.Map<VinylDto>(updated);
        }

        public async Task<VinylDto> DeleteVinylAsync(Guid id)
        {
            var deleted = await _vinylRepository.DeleteVinylAsync(id)
                ?? throw new NotFoundException("Vinyl", id);

            return _mapper.Map<VinylDto>(deleted);
        }
    }
}
