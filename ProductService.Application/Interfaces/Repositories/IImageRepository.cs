namespace ProductService.Application.Interfaces.Repositories
{
    public interface IImageRepository
    {
        Task SaveAsync(Stream fileStream, string fullPath);
    }
}
