using CinemaBooking.Models;
using CinemaBooking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CinemaBooking.Controllers
{
    public class ActorController : Controller
    {
        private readonly IActorService _actorService;

        public ActorController(IActorService actorService)
        {
            _actorService = actorService;
        }

        public async Task<IActionResult> Index()
        {
            var actors = await _actorService.GetAllAsync();
            return View(actors);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Actor actor, IFormFile? Img)
        {
            if (!ModelState.IsValid) return View(actor);

            await _actorService.CreateAsync(actor, Img);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var actor = await _actorService.GetByIdAsync(id);
            if (actor == null) return NotFound();
            return View(actor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Actor actor, IFormFile? Img)
        {
            if (!ModelState.IsValid) return View(actor);

            await _actorService.UpdateAsync(actor, Img);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _actorService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
