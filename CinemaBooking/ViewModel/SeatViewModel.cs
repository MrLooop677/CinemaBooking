namespace CinemaBooking.ViewModel
{
    public class SeatViewModel
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; }
        public bool IsPremium { get; set; }
        public bool IsDisabledAccess { get; set; }
    }
}
