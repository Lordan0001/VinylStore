namespace ProductService.Domain.Models
{
    public class Vinyl
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;  
        public string? Description { get; set; }          
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }           

        public Guid AlbumId { get; set; }
        public Album Album { get; set; } = null!;

        public Stock Stock { get; set; } = null!;
    }
}
