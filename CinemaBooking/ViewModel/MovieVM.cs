using CinemaBooking.Models;


namespace CinemaBooking.ViewModel
{
    public class MovieVM
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Cinema> Cinemas { get; set; }
        public Movie? Movie { get; set; }
    }
}
