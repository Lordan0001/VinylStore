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
            var vinyl = await _vinylRepository.GetVinylByIdAsync(id) ??
                throw new NotFoundException($"Vinyl with id '{id}' was not found.");

            return _mapper.Map<VinylDto>(vinyl);
        }

        public async Task<List<VinylDto>> GetVinylsAsync()
        {
            var vinyls = await _vinylRepository.GetVinylsAsync();
            return _mapper.Map<List<VinylDto>>(vinyls);
        }

        public async Task<VinylDto> CreateVinylAsync(VinylDto vinylDto)
        {
            ValidationResult result = await _validator.ValidateAsync(vinylDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var vinyl = _mapper.Map<Vinyl>(vinylDto);
            var created = await _vinylRepository.CreateVinylAsync(vinyl);
            return _mapper.Map<VinylDto>(created);
        }

        public async Task<VinylDto> UpdateVinylAsync(VinylDto vinylDto)
        {
            ValidationResult result = await _validator.ValidateAsync(vinylDto);
            if (!result.IsValid)
                throw new FluentValidation.ValidationException(string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));

            var existing = await _vinylRepository.GetVinylByIdAsync(vinylDto.Id) ??
                throw new NotFoundException($"'{vinylDto.Id}' was not found.");

            _mapper.Map(vinylDto, existing);
            var updated = await _vinylRepository.UpdateVinylAsync(existing);
            return _mapper.Map<VinylDto>(updated);
        }

        public async Task<VinylDto> DeleteVinylAsync(Guid id)
        {
            var deleted = await _vinylRepository.DeleteVinylAsync(id);

            if (deleted == null)
                throw new NotFoundException($"Vinyl with id '{id}' was not found.");

            return _mapper.Map<VinylDto>(deleted);
        }
    }
}
