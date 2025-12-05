using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetStocksAsync();
        Task<Stock> GetStockByIdAsync(Guid id);
        Task<Stock> CreateStockAsync(Stock Stock);
        Task<Stock> UpdateStockAsync(Stock Stock);
        Task<Stock> DeleteStockAsync(Guid id);
        Task<Stock> GetByVinylIdAsync(Guid vinylId);

    }
}
