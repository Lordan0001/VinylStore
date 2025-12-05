using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepository;
        private readonly IMapper _mapper;


        public StockService(IStockRepository stockRepository, IMapper mapper)
        {
            _stockRepository = stockRepository;
            _mapper = mapper;
        }

        public async Task<List<StockDto>> GetStocksAsync()
        {
            var stocks = await _stockRepository.GetStocksAsync();
            return _mapper.Map<List<StockDto>>(stocks);
        }
        public async Task<StockDto> GetStockByIdAsync(Guid vinylId)
        {
            var stock = await _stockRepository.GetStockByIdAsync(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> GetByVinylIdAsync(Guid vinylId)
        {
            var stock = await _stockRepository.GetByVinylIdAsync(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> CreateStockAsync(StockDto stockDto)
        {
            var stock = _mapper.Map<Stock>(stockDto);

            var created = await _stockRepository.CreateStockAsync(stock);

            return _mapper.Map<StockDto>(created);
        }

        public async Task<StockDto> UpdateStockAsync(Guid id, StockDto stockDto)
        {
            var existing = await _stockRepository.GetStockByIdAsync(id);

            if (existing == null)
                throw new NotFoundException($"Stock with id '{id}' not found.");

            var updatedEntity = _mapper.Map(stockDto, existing);

            var updated = await _stockRepository.UpdateStockAsync(updatedEntity);

            return _mapper.Map<StockDto>(updated);
        }
        public async Task<StockDto> DeleteStockAsync(Guid id)
        {
            var deleted = await _stockRepository.DeleteStockAsync(id);

            if (deleted == null)
                throw new NotFoundException($"Stock with id '{id}' not found.");

            return _mapper.Map<StockDto>(deleted);
        }
        public async Task<bool> TryDecreaseAsync(Guid vinylId, int amount)
        {
            var stock = await _stockRepository.GetByVinylIdAsync(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            try
            {
                stock.DecreaseQuantity(amount);
            }
            catch (ArgumentException ex)
            {
                throw new DomainException(ex.Message);
            }
            catch (InvalidOperationException)
            {
                return false;
            }

            await _stockRepository.UpdateStockAsync(stock);
            return true;
        }

        public async Task IncreaseAsync(Guid vinylId, int amount)
        {
            if (amount <= 0)
                throw new DomainException("Amount must be > 0");

            var stock = await _stockRepository.GetByVinylIdAsync(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            stock.Quantity += amount;

            await _stockRepository.UpdateStockAsync(stock);
        }

    }
}
