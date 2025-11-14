using CinemaBooking.Models;
using CinemaBooking.Services.Interfaces;
using CinemaBooking.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace CinemaBooking.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly ICategoryService _categoryService;
        private readonly ICinemaService _cinemaService;
        private readonly IActorService _actorService;

        public MovieController(IMovieService movieService, ICategoryService categoryService, ICinemaService cinemaService, IActorService actorService)
        {
            _movieService = movieService;
            _categoryService = categoryService;
            _cinemaService = cinemaService;
            _actorService = actorService;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _movieService.GetAllAsync();
            return View(movies);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var cinemas = await _cinemaService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();
            var actors = await _actorService.GetAllAsync();

            var movieVM = new MovieVM
            {
                Categories = categories.ToList(),
                Cinemas = cinemas.ToList()
            };

            ViewBag.ActorsList = actors.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Name
            }).ToList();

            return View(movieVM);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Movie movie, IFormFile? Img, List<IFormFile>? SubImgs, List<int>? Actors)
        {
            if (!ModelState.IsValid) return View(movie);

            await _movieService.CreateAsync(movie, Img, SubImgs, Actors);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null) return NotFound();

            TempData["success"] = "Saved successfully";
            return View(movie);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null) return NotFound();

            var categories = await _categoryService.GetAllAsync();
            var cinemas = await _cinemaService.GetAllAsync();
            var actors = await _actorService.GetAllAsync();

            ViewBag.Categories = categories.ToList();
            ViewBag.Cinemas = cinemas.ToList();
            ViewBag.ActorsList = actors.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.Name
            }).ToList();

            return View(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Movie movie, IFormFile? Img, List<IFormFile>? SubImgs, List<int>? Actors)
        {
            if (!ModelState.IsValid) return View(movie);

            await _movieService.UpdateAsync(movie, Img, SubImgs, Actors);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _movieService.DeleteAsync(id);
            TempData["success"] = "Movie deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
