using Lavrova_LR2.Models;
using Lavrova_LR2.Data;
using Microsoft.EntityFrameworkCore;

namespace Lavrova_LR2.Services
{
    public class PerformanceService
    {
        private readonly AppDbContext _db;

        public PerformanceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Performance>> GetAllPerformances()
        {
            return await _db.Performances
                .Include(p => p.Theatre)
                .ToListAsync();
        }

        public async Task<Performance> GetPerformanceById(Guid id)
        {
            return await _db.Performances
                .Include(p => p.Theatre)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Guid> CreatePerformance(
            string title,
            string description,
            string genre,
            Guid theatreId,
            string contact,
            DateTime startTime,
            int durationMinutes)
        {
            // Проверка пересечения
            if (!await IsTimeSlotAvailable(theatreId, startTime, durationMinutes))
                throw new InvalidOperationException("В это время у театра уже есть другое представление.");

            var perf = new Performance
            {
                Title = title,
                Description = description,
                Genre = genre,
                TheatreId = theatreId,
                Contact = contact,
                StartTime = startTime,
                DurationMinutes = durationMinutes
            };

            _db.Performances.Add(perf);
            await _db.SaveChangesAsync();

            return perf.Id;
        }

        public async Task<Guid> UpdatePerformance(Guid id, DateTime newStartTime)
        {
            var perf = await _db.Performances.FindAsync(id);
            if (perf == null)
                throw new KeyNotFoundException("Performance not found");

            // Проверка пересечения
            if (!await IsTimeSlotAvailable(perf.TheatreId, newStartTime, perf.DurationMinutes, perf.Id))
                throw new InvalidOperationException("В это время у театра уже есть другое представление.");

            perf.StartTime = newStartTime;

            await _db.SaveChangesAsync();
            return perf.Id;
        }


        public async Task DeletePerformance(Guid id)
        {
            var perf = await _db.Performances.FindAsync(id);
            if (perf == null)
                throw new KeyNotFoundException("Performance not found");

            _db.Performances.Remove(perf);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Performance>> GetPerformancesByTheatre(string theatreName)
        {
            return await _db.Performances
                .Include(p => p.Theatre)
                .Where(p => p.Theatre.Name.Contains(theatreName))
                .ToListAsync();
        }

        
        public async Task<bool> UpdateRegisteredCountAsync(Guid id, int registeredCount)
        {
            var perf = await _db.Performances.FindAsync(id);
            if (perf == null)
                return false;

            perf.RegisteredCount = registeredCount;
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<bool> IsTimeSlotAvailable(Guid theatreId, DateTime startTime, Guid? excludePerformanceId = null)
        {
            return !await _db.Performances.AnyAsync(p =>
                p.TheatreId == theatreId &&
                p.StartTime == startTime &&
                (excludePerformanceId == null || p.Id != excludePerformanceId)
            );
        }
        private async Task<bool> IsTimeSlotAvailable(
        Guid theatreId,
        DateTime newStart,
        int newDuration,
        Guid? excludeId = null)
        {
            var newEnd = newStart.AddMinutes(newDuration);

            return !await _db.Performances.AnyAsync(p =>
                p.TheatreId == theatreId &&
                (excludeId == null || p.Id != excludeId) &&

                // Проверка пересечения интервалов
                newStart < p.StartTime.AddMinutes(p.DurationMinutes) &&
                newEnd > p.StartTime
            );
        }

    }
}
