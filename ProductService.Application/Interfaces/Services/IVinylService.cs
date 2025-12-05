using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IVinylService
    {
        Task<List<VinylDto>> GetVinylsAsync();
        Task<VinylDto> GetVinylByIdAsync(Guid id);
        Task<VinylDto> CreateVinylAsync(VinylDto Vinyl);
        Task<VinylDto> UpdateVinylAsync(Guid id, VinylDto Vinyl);
        Task<VinylDto> DeleteVinylAsync(Guid id);
    }
}
