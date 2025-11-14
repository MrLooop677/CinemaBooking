using CinemaBooking.Models;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaBooking.Services.Interfaces
{
    public interface IActorService
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor?> GetByIdAsync(int id);
        Task CreateAsync(Actor actor, IFormFile? imageFile);
        Task UpdateAsync(Actor actor, IFormFile? imageFile);
        Task DeleteAsync(int id);
    }
}
