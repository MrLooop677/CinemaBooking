using System.ComponentModel.DataAnnotations;

namespace CinemaBooking.Models
{
    public class Cinema
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;

        public string? Image { get; set; }

        public ICollection<Movie>? Movies { get; set; }
    }
}
