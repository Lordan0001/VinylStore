namespace ProductService.Application.Dto
{
    public class ImageUploadDto
    {
        public Stream FileStream { get; set; } = Stream.Null;
        public string FileName { get; set; } = string.Empty;
    }
}
