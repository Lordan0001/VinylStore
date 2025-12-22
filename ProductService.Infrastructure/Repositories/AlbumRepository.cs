using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Models;
using ProductService.Infrastructure.Context;

namespace ProductService.Infrastructure.Repositories
{
    public class AlbumRepository : IAlbumRepository
    {
        private readonly MainContext _context;

        public AlbumRepository(MainContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByIdAsync(Guid id)
        {
            return _context.Albums.AnyAsync(x => x.Id == id);
        }
    
        public async Task<List<Album>> GetAlbumsAsync()
        {
            return await _context.Albums.ToListAsync();
        }

        public async Task<Album> GetAlbumByIdAsync(Guid id)
        {
            return await _context.Albums.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Album> CreateAlbumAsync(Album album)
        {
            await _context.Albums.AddAsync(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<Album> UpdateAlbumAsync(Album album)
        {
            _context.Albums.Update(album);
            await _context.SaveChangesAsync();
            return album;
        }

        public async Task<Album> DeleteAlbumAsync(Guid id)
        {
            var album = await _context.Albums.FindAsync(id);
            _context.Albums.Remove(album);
            await _context.SaveChangesAsync();
            return album;
        }
    }
}
