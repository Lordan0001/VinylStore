using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Application.Interfaces.Services;

namespace ProductService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet("stocks/{id:guid}")]
        public async Task<ActionResult<StockDto>> GetStockById(Guid id)
        {
            var stock = await _stockService.GetStockById(id);
            return Ok(stock);
        }

        [HttpGet("stocks")]
        public async Task<ActionResult<List<StockDto>>> GetStocks()
        {
            var stocks = await _stockService.GetStocks();
            return Ok(stocks);
        }

        [HttpPost("stocks")]
        public async Task<ActionResult<StockDto>> CreateStock(StockDto stockDto)
        {
            var createdStock = await _stockService.CreateStock(stockDto);
            return Ok(createdStock);
        }

        [HttpPut("stocks/{id:guid}")]
        public async Task<ActionResult<StockDto>> UpdateStock(Guid id, StockDto stockDto)
        {
            var updatedStock = await _stockService.UpdateStock(id, stockDto);
            return Ok(updatedStock);
        }

        [HttpDelete("stocks/{id:guid}")]
        public async Task<ActionResult> DeleteStock(Guid id)
        {
            var deletedStock = await _stockService.DeleteStock(id);
            return Ok(deletedStock);
        }

        //[HttpPost("stocks/reserve")]
        //public async Task<ActionResult<bool>> ReserveStock([FromBody] ReserveStockRequestDto request)
        //{
        //    var result = await _stockService.TryReserve(request.VinylId, request.Amount);
        //    if (!result)
        //        return BadRequest("Not enough stock available.");
        //    return Ok(true);
        //}
    }
}
