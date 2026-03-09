using Lavrova_LR2.Contracts;
using Lavrova_LR2.Data;
using Lavrova_LR2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lavrova_LR2.Services
{
    public class TheatreService
    {
        private readonly AppDbContext _db;

        public TheatreService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<TheatreResponse>> GetAllAsync()

        {
            var theatres = await _db.Theatres
                .Include(t => t.Performances)
                .ToListAsync();

           return theatres.Select(t => new TheatreResponse(
                t.Id,
                t.Name,
                t.Address,
                t.Performances.Select(p => p.Title).ToList(),
                t.Performances.Sum(p => p.RegisteredCount)
            )).ToList();
        }

        public async Task<Theatre?> GetByIdAsync(Guid id)
        {
            return await _db.Theatres
                .Include(t => t.Performances) // важно включить Performances
                .FirstOrDefaultAsync(t => t.Id == id);
        }


        public async Task<Guid> CreateTheatre(string name, string address)
        {
            var theatre = new Theatre
            {
                Name = name,
                Address = address
            };

            _db.Theatres.Add(theatre);
            await _db.SaveChangesAsync();
            return theatre.Id;
        }

        public async Task<Guid> UpdateTheatre(Guid id, string name, string address)
        {
            var theatre = await _db.Theatres.FindAsync(id);
            if (theatre == null)
                throw new KeyNotFoundException("Theatre not found");

            theatre.Name = name;
            theatre.Address = address;

            await _db.SaveChangesAsync();
            return theatre.Id;
        }

        public async Task DeleteTheatre(Guid id)
        {
            var theatre = await _db.Theatres.FindAsync(id);
            if (theatre == null)
                throw new KeyNotFoundException("Theatre not found");

            _db.Theatres.Remove(theatre);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Theatre>> GetTheatresByPerformance(string title)
        {
            return await _db.Theatres
                .Include(t => t.Performances)
                .Where(t => t.Performances.Any(p => p.Title.Contains(title)))
                .ToListAsync();
        }
    }
}