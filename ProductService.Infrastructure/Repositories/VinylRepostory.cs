using Microsoft.EntityFrameworkCore;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Domain.Models;
using ProductService.Infrastructure.Context;

namespace ProductService.Infrastructure.Repositories
{
    public class VinylRepository : IVinylRepository
    {
        private readonly MainContext _context;

        public VinylRepository(MainContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsByIdAsync(Guid id)
        {
            return _context.Vinyls.AnyAsync(x => x.Id == id);
        }

        public async Task<List<Vinyl>> GetVinylsAsync()
        {
            return await _context.Vinyls.ToListAsync();
        }

        public async Task<Vinyl> GetVinylByIdAsync(Guid id)
        {
            return await _context.Vinyls.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Vinyl> CreateVinylAsync(Vinyl vinyl)
        {
            await _context.Vinyls.AddAsync(vinyl);
            await _context.SaveChangesAsync();
            return vinyl;
        }

        public async Task<Vinyl> UpdateVinylAsync(Vinyl vinyl)
        {
            _context.Vinyls.Update(vinyl);
            await _context.SaveChangesAsync();
            return vinyl;
        }

        public async Task<Vinyl> DeleteVinylAsync(Guid id)
        {
            var vinyl = await _context.Vinyls.FindAsync(id);

            _context.Vinyls.Remove(vinyl);
            await _context.SaveChangesAsync();
            return vinyl;
        }
    }
}
