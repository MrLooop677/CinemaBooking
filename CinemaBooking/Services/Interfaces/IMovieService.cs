using CinemaBooking.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaBooking.Services.Interfaces
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task CreateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, List<int>? actorIds);
        Task UpdateAsync(Movie movie, IFormFile? mainImage, List<IFormFile>? subImages, List<int>? actorIds);
        Task DeleteAsync(int id);
    }
}
