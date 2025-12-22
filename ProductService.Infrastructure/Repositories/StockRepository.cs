using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Models;
using ProductService.Infrastructure.Context;

namespace ProductService.Infrastructure.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly MainContext _context;

        public StockRepository(MainContext context)
        {
            _context = context;
        }

        public async Task<Stock> GetStockByIdAsync(Guid id)
        {
            return await _context.Stocks.Include(s => s.Vinyl).FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stock> GetByVinylIdAsync(Guid vinylId)
        {
            return await _context.Stocks.Include(s => s.Vinyl).FirstOrDefaultAsync(s => s.VinylId == vinylId);
        }

        public async Task<List<Stock>> GetStocksAsync()
        {
            return await _context.Stocks.Include(s => s.Vinyl).ToListAsync();
        }

        public async Task<Stock> CreateStockAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock> UpdateStockAsync(Stock stock)
        {
            _context.Stocks.Update(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<Stock> DeleteStockAsync(Guid id)
        {
            var stock = await _context.Stocks.FindAsync(id);

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();
            return stock;
        }
    }
}
