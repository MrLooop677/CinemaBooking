using CinemaBooking.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaBooking.Services.Interfaces
{
    public interface ICinemaService
    {
        Task<IEnumerable<Cinema>> GetAllAsync();
        Task<Cinema?> GetByIdAsync(int id);
        Task CreateAsync(Cinema cinema, IFormFile? imageFile);
        Task UpdateAsync(Cinema cinema, IFormFile? imageFile);
        Task DeleteAsync(int id);
    }
}
