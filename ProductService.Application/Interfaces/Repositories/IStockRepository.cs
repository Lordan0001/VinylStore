using ProductService.Domain.Models;

namespace ProductService.Application.Interfaces.Repositories
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetStocks();
        Task<Stock> GetStockById(Guid id);
        Task<Stock> CreateStock(Stock Stock);
        Task<Stock> UpdateStock(Stock Stock);
        Task<Stock> DeleteStock(Guid id);
        Task<Stock> GetByVinylId(Guid vinylId);

    }
}
