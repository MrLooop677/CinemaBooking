using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using CinemaBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaBooking.Services
{
    public class ActorService : IActorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public ActorService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actors.AsNoTracking().ToListAsync();
        }

        public async Task<Actor?> GetByIdAsync(int id)
        {
            return await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CreateAsync(Actor actor, IFormFile? imageFile)
        {
            if (imageFile != null)
            {
                actor.Image = await _fileService.SaveFileAsync(imageFile, "Actors");
            }

            await _context.Actors.AddAsync(actor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Actor actor, IFormFile? imageFile)
        {
            var existing = await _context.Actors.FirstOrDefaultAsync(a => a.Id == actor.Id);
            if (existing == null) return;

            existing.Name = actor.Name;

            if (imageFile != null)
            {
                _fileService.DeleteFile(existing.Image, "Actors");
                existing.Image = await _fileService.SaveFileAsync(imageFile, "Actors");
            }

            _context.Actors.Update(existing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);
            if (actor == null) return;

            _fileService.DeleteFile(actor.Image, "Actors");
            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();
        }
    }
}
