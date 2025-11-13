using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;
using ProductService.Domain.Models;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("products/{id:guid}")]
        public async Task<ActionResult<Product>> GetProductById(Guid id)
        {
            var products = await _productService.GetProductById(id);
            return Ok(products);
        }

        [HttpGet("products")]
        public async Task<ActionResult<Product>> GetProducts()
        {
            var products = await _productService.GetProducts();
            return Ok(products);
        }

        [HttpPost("products")]
        public async Task<ActionResult<ProductDto>> CreateProduct(ProductDto productDto)
        {
            var products = await _productService.CreateProduct(productDto);
            return Ok(products);
        }

        [HttpPut("products/{id:guid}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(Guid id, ProductDto productDto)
        {
            var products = await _productService.UpdateProduct(id, productDto);
            return Ok(products);
        }

        [HttpDelete("products/{id:guid}")]
        public async Task<ActionResult> DeleteProduct(Guid id)
        {
            var products = await _productService.DeleteProduct(id);
            return Ok(products);
        }

    }
}
