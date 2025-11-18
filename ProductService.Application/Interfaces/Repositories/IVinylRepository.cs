using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IVinylRepository
    {
        Task<List<Vinyl>> GetVinyls();
        Task<Vinyl> GetVinylById(Guid id);
        Task<Vinyl> CreateVinyl(Vinyl Vinyl);
        Task<Vinyl> UpdateVinyl(Vinyl Vinyl);
        Task<Vinyl> DeleteVinyl(Guid id);
    }
}
