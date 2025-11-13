using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Models;

namespace ProductService.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly MainContext _mainContext;

        public ProductRepository(MainContext mainContext)
        {
            _mainContext = mainContext;
        }

        public async Task<Product> GetProductById(Guid id)
        {
            return await _mainContext.Products.FirstOrDefaultAsync(a => a.ProductId == id);

        }
        public async Task<List<Product>> GetProducts()
        {
            return await _mainContext.Products.ToListAsync();
        }

        public async Task<Product> CreateProduct(Product product)
        {
            await _mainContext.Products.AddAsync(product);
            await _mainContext.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            _mainContext.Products.Update(product);
            await _mainContext.SaveChangesAsync();
            return product;
        }

        public async Task<Product> DeleteProduct(Guid id)
        {
            var product = await _mainContext.Products.FirstOrDefaultAsync(a => a.ProductId == id);
            _mainContext.Remove(product);
            await _mainContext.SaveChangesAsync();
            return product;
        }
    }

}
