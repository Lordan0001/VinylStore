using ProductService.Application.Interfaces.Repositories;

namespace ProductService.Infrastructure.Repositories
{
    public class ImageRepository : IImageRepository
    {
        public async Task SaveAsync(Stream fileStream, string fullPath)
        {
            using var fs = new FileStream(fullPath, FileMode.Create);
            await fileStream.CopyToAsync(fs);
        }
    }
}
