using CinemaBooking.DataAccess;
using CinemaBooking.Models;
using CinemaBooking.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaBooking.Services
{
    public class MovieService : IMovieService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public MovieService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task CreateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, List<int>? actorIds)
        {
            if (mainImage != null)
            {
                movie.MainImage = await _fileService.SaveFileAsync(mainImage, "Movies");
            }

            if (subImages != null && subImages.Count > 0)
            {
                movie.SubImages = new List<string>();
                foreach (var subImg in subImages)
                {
                    var f = await _fileService.SaveFileAsync(subImg, "MovieSubImg");
                    movie.SubImages.Add(f);
                }
            }

            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();

            if (actorIds != null && actorIds.Count > 0)
            {
                foreach (var actorId in actorIds)
                {
                    var movieActor = new MovieActor { MovieId = movie.Id, ActorId = actorId };
                    await _context.MovieActors.AddAsync(movieActor);
                }
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, List<int>? actorIds)
        {
            var existing = await _context.Movies.Include(m => m.MovieActors).FirstOrDefaultAsync(m => m.Id == movie.Id);
            if (existing == null) return;

            existing.Name = movie.Name;
            existing.Description = movie.Description;
            existing.Price = movie.Price;
            existing.CinemaId = movie.CinemaId;
            existing.CategoryId = movie.CategoryId;

            if (mainImage != null)
            {
                _fileService.DeleteFile(existing.MainImage, "Movies");
                existing.MainImage = await _fileService.SaveFileAsync(mainImage, "Movies");
            }

            if (subImages != null && subImages.Count > 0)
            {
                // delete old subimages
                if (existing.SubImages != null)
                {
                    foreach (var old in existing.SubImages)
                        _fileService.DeleteFile(old, "MovieSubImg");
                }
                existing.SubImages = new List<string>();
                foreach (var subImg in subImages)
                {
                    var f = await _fileService.SaveFileAsync(subImg, "MovieSubImg");
                    existing.SubImages.Add(f);
                }
            }

            // update actor relations if provided
            if (actorIds != null)
            {
                // remove existing relations
                var existingRelations = _context.MovieActors.Where(ma => ma.MovieId == existing.Id);
                _context.MovieActors.RemoveRange(existingRelations);

                foreach (var actorId in actorIds)
                {
                    await _context.MovieActors.AddAsync(new MovieActor { MovieId = existing.Id, ActorId = actorId });
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Movies.Include(m => m.MovieActors).FirstOrDefaultAsync(m => m.Id == id);
            if (existing == null) return;

            // delete images
            if (!string.IsNullOrEmpty(existing.MainImage))
                _fileService.DeleteFile(existing.MainImage, "Movies");

            if (existing.SubImages != null)
            {
                foreach (var s in existing.SubImages)
                    _fileService.DeleteFile(s, "MovieSubImg");
            }

            // remove relations
            if (existing.MovieActors != null)
                _context.MovieActors.RemoveRange(existing.MovieActors);

            _context.Movies.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}
