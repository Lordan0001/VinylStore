namespace ProductService.Application.Dto
{
    public class AlbumDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public Guid ArtistId { get; set; }
    }
}
