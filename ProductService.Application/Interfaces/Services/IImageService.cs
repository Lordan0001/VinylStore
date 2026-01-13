namespace ProductService.Application.Interfaces.Services
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(Stream fileStream, string fileName);
    }
}
