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

        public async Task<List<StockDto>> GetStocks()
        {
            var stocks = await _stockRepository.GetStocks();
            return _mapper.Map<List<StockDto>>(stocks);
        }
        public async Task<StockDto> GetStockById(Guid vinylId)
        {
            var stock = await _stockRepository.GetStockById(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> GetByVinylId(Guid vinylId)
        {
            var stock = await _stockRepository.GetByVinylId(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> CreateStock(StockDto stockDto)
        {
            var stock = _mapper.Map<Stock>(stockDto);

            var created = await _stockRepository.CreateStock(stock);

            return _mapper.Map<StockDto>(created);
        }

        public async Task<StockDto> UpdateStock(Guid id, StockDto stockDto)
        {
            var existing = await _stockRepository.GetStockById(id);

            if (existing == null)
                throw new NotFoundException($"Stock with id '{id}' not found.");

            var updatedEntity = _mapper.Map(stockDto, existing);

            var updated = await _stockRepository.UpdateStock(updatedEntity);

            return _mapper.Map<StockDto>(updated);
        }
        public async Task<StockDto> DeleteStock(Guid id)
        {
            var deleted = await _stockRepository.DeleteStock(id);

            if (deleted == null)
                throw new NotFoundException($"Stock with id '{id}' not found.");

            return _mapper.Map<StockDto>(deleted);
        }
        public async Task<bool> TryDecrease(Guid vinylId, int amount)
        {
            var stock = await _stockRepository.GetByVinylId(vinylId);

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

            await _stockRepository.UpdateStock(stock);
            return true;
        }

        public async Task Increase(Guid vinylId, int amount)
        {
            if (amount <= 0)
                throw new DomainException("Amount must be > 0");

            var stock = await _stockRepository.GetByVinylId(vinylId);

            if (stock == null)
                throw new NotFoundException($"Stock for vinyl '{vinylId}' not found.");

            stock.Quantity += amount;

            await _stockRepository.UpdateStock(stock);
        }

    }
}
