namespace ProductService.Application.Dto
{
    public class VinylDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public Guid AlbumId { get; set; }

    }
}
