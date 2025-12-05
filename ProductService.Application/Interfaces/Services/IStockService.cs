using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IStockService
    {
        Task<List<StockDto>> GetStocksAsync();
        Task<StockDto> GetStockByIdAsync(Guid id);
        Task<StockDto> CreateStockAsync(StockDto Stock);
        Task<StockDto> UpdateStockAsync(Guid id, StockDto Stock);
        Task<StockDto> DeleteStockAsync(Guid id);

        Task<StockDto> GetByVinylIdAsync(Guid vinylId);
        Task<bool> TryDecreaseAsync(Guid vinylId, int amount);
        Task IncreaseAsync(Guid vinylId, int amount);


    }
}
