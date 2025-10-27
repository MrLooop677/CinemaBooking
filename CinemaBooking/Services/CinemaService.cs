using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using CinemaBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaBooking.Services
{
    public class CinemaService : ICinemaService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public CinemaService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IEnumerable<Cinema>> GetAllAsync()
        {
            return await _context.Cinemas.AsNoTracking().ToListAsync();
        }

        public async Task<Cinema?> GetByIdAsync(int id)
        {
            return await _context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task CreateAsync(Cinema cinema, IFormFile? imageFile)
        {
            if (imageFile != null)
            {
                cinema.Image = await _fileService.SaveFileAsync(imageFile, "Cinemas");
            }

            await _context.Cinemas.AddAsync(cinema);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cinema cinema, IFormFile? imageFile)
        {
            var existing = await _context.Cinemas.FirstOrDefaultAsync(c => c.Id == cinema.Id);
            if (existing == null) return;

            existing.Name = cinema.Name;

            if (imageFile != null)
            {
                _fileService.DeleteFile(existing.Image, "Cinemas");
                existing.Image = await _fileService.SaveFileAsync(imageFile, "Cinemas");
            }

            _context.Cinemas.Update(existing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Cinemas.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null) return;

            _fileService.DeleteFile(existing.Image, "Cinemas");
            _context.Cinemas.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}
