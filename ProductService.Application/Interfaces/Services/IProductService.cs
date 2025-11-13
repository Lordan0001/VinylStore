using ProductService.Application.Dto;

namespace ProductService.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProducts();
        Task<ProductDto> GetProductById(Guid id);
        Task<ProductDto> CreateProduct(ProductDto product);
        Task<ProductDto> UpdateProduct(Guid id, ProductDto product);
        Task<ProductDto> DeleteProduct(Guid id);

    }
}
