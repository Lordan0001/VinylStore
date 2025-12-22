using FluentValidation;
using MapsterMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Application.Validation;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class StockService : IStockService
    {
        private readonly IStockRepository _stockRepository;
        private readonly IMapper _mapper;
        private readonly IValidator<StockDto> _validator;
        public StockService(IStockRepository stockRepository, IMapper mapper, IValidator<StockDto> validator)
        {
            _stockRepository = stockRepository;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<List<StockDto>> GetStocksAsync()
        {
            var stocks = await _stockRepository.GetStocksAsync();
            return _mapper.Map<List<StockDto>>(stocks);
        }
        public async Task<StockDto> GetStockByIdAsync(Guid vinylId)
        {
            var stock = await _stockRepository.GetStockByIdAsync(vinylId)
                ?? throw new NotFoundException("Stock", vinylId);

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> GetByVinylIdAsync(Guid vinylId)
        {
            var stock = await _stockRepository.GetByVinylIdAsync(vinylId)
                ?? throw new NotFoundException("Stock", vinylId);

            return _mapper.Map<StockDto>(stock);
        }
        public async Task<StockDto> CreateStockAsync(StockDto stockDto)
        {
            ValidationGuard.Validate(stockDto, _validator);

            if (stockDto.Quantity < 0)
                throw new BusinessRuleException("Stock quantity cannot be negative");

            var stock = _mapper.Map<Stock>(stockDto);
            var created = await _stockRepository.CreateStockAsync(stock);

            return _mapper.Map<StockDto>(created);
        }

        public async Task<StockDto> UpdateStockAsync(StockDto stockDto)
        {
            ValidationGuard.Validate(stockDto, _validator);

            var existing = await _stockRepository.GetStockByIdAsync(stockDto.Id)
                ?? throw new NotFoundException("Stock", stockDto.Id);

            if (stockDto.Quantity < 0)
                throw new BusinessRuleException("Stock quantity cannot be negative");

            _mapper.Map(stockDto, existing);
            var updated = await _stockRepository.UpdateStockAsync(existing);

            return _mapper.Map<StockDto>(updated);
        }
        public async Task<StockDto> DeleteStockAsync(Guid id)
        {
            var deleted = await _stockRepository.DeleteStockAsync(id)
                ?? throw new NotFoundException("Stock", id);

            return _mapper.Map<StockDto>(deleted);
        }

    }
}
