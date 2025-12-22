namespace ProductService.Domain.Models
{
    public class Stock
    {
        public Guid Id { get; set; }

        public Guid VinylId { get; set; }
        public Vinyl Vinyl { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
