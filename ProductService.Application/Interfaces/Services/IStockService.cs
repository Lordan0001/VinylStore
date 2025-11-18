using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IStockService
    {
        Task<List<StockDto>> GetStocks();
        Task<StockDto> GetStockById(Guid id);
        Task<StockDto> CreateStock(StockDto Stock);
        Task<StockDto> UpdateStock(Guid id, StockDto Stock);
        Task<StockDto> DeleteStock(Guid id);

        Task<StockDto> GetByVinylId(Guid vinylId);
        Task<bool> TryDecrease(Guid vinylId, int amount);
        Task Increase(Guid vinylId, int amount);


    }
}
