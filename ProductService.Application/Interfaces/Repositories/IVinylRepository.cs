using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IVinylRepository
    {
        Task<bool> ExistsByIdAsync(Guid id);
        Task<List<Vinyl>> GetVinylsAsync();
        Task<Vinyl> GetVinylByIdAsync(Guid id);
        Task<Vinyl> CreateVinylAsync(Vinyl Vinyl);
        Task<Vinyl> UpdateVinylAsync(Vinyl Vinyl);
        Task<Vinyl> DeleteVinylAsync(Guid id);
    }
}
