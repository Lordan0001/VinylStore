using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Models;
using ProductService.Infrastructure.Context;

namespace ProductService.Infrastructure.Repositories
{
    public class ArtistRepository : IArtistRepository
    {
        private readonly MainContext _context;

        public ArtistRepository(MainContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByIdAsync(Guid id)
        {
            return _context.Artists.AnyAsync(x => x.Id == id);
        }

        public async Task<List<Artist>> GetArtistsAsync()
        {
            return await _context.Artists.ToListAsync();
        }

        public async Task<Artist> GetArtistByIdAsync(Guid id)
        {
            return await _context.Artists.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Artist> CreateArtistAsync(Artist artist)
        {
            await _context.Artists.AddAsync(artist);
            await _context.SaveChangesAsync();
            return artist;
        }

        public async Task<Artist> UpdateArtistAsync(Artist artist)
        {
            _context.Artists.Update(artist);
            await _context.SaveChangesAsync();
            return artist;
        }

        public async Task<Artist> DeleteArtistAsync(Guid id)
        {
            var artist = await _context.Artists.FindAsync(id);

            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
            return artist;
        }
    }
}
