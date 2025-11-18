using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IVinylService
    {
        Task<List<VinylDto>> GetVinyls();
        Task<VinylDto> GetVinylById(Guid id);
        Task<VinylDto> CreateVinyl(VinylDto Vinyl);
        Task<VinylDto> UpdateVinyl(Guid id, VinylDto Vinyl);
        Task<VinylDto> DeleteVinyl(Guid id);
    }
}
