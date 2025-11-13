using AutoMapper;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Domain.Models;

namespace ProductService.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<ProductDto> GetProductById(Guid id)
        {
            var products = await _productRepository.GetProductById(id);

            if (products == null)
                throw new NotFoundException($"Product with id '{id}' was not found.");

            return _mapper.Map<ProductDto>(products);
        }
        public async Task<List<ProductDto>> GetProducts()
        {
            var products = await _productRepository.GetProducts();
            return _mapper.Map<List<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateProduct(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            var createdProduct = await _productRepository.CreateProduct(product);
            return _mapper.Map<ProductDto>(createdProduct);
        }

        public async Task<ProductDto> UpdateProduct(Guid id, ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            product.ProductId = id;
            var updatedProduct = await _productRepository.UpdateProduct(product);
            return _mapper.Map<ProductDto>(updatedProduct);
        }

        public async Task<ProductDto> DeleteProduct(Guid id)
        {
            var deletedAlbum = await _productRepository.DeleteProduct(id);

            if (deletedAlbum == null)
                throw new NotFoundException($"Product with id '{id}' was not found.");

            return _mapper.Map<ProductDto>(deletedAlbum);
        }
    }
}
