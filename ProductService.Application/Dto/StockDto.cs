using ProductService.Domain.Models;

namespace ProductService.Application.Dto
{
    public class StockDto
    {
        public Guid Id { get; set; }

        public Guid VinylId { get; set; }
        public int Quantity { get; set; }
    }
}
